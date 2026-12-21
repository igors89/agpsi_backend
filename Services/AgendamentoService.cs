using System.Data;
using agpsi_backend.DTOs;
using agpsi_backend.Models;
using agpsi_backend.Repositories;

namespace agpsi_backend.Services;

public class AgendamentoService : IAgendamentoService
{
    private readonly IAgendamentoRepository _repository;
    private readonly IPacienteRepository _pacientes;
    private readonly IGoogleAgendaService _google;
    private readonly ILogger<AgendamentoService> _logger;

    public AgendamentoService(IAgendamentoRepository repository, IPacienteRepository pacientes,
        IGoogleAgendaService google, ILogger<AgendamentoService> logger)
    {
        _repository = repository;
        _pacientes = pacientes;
        _google = google;
        _logger = logger;
    }

    public async Task<List<AgendamentoRespostaDTO>> Listar(int? pacienteId = null, bool pendentes = false, DateOnly? mes = null)
    {
        if (pacienteId.HasValue)
            await ValidarPaciente(pacienteId.Value);

        return await _repository.Listar(pacienteId, pendentes, mes);
    }

    public async Task<AgendamentoRespostaDTO> Buscar(int id) =>
        await _repository.Buscar(id) ?? throw new KeyNotFoundException("Agendamento não encontrado.");

    public async Task<int> Criar(AgendamentoDTO dto)
    {
        await ValidarPaciente(dto.PacienteId);

        var agendamento = new Agendamento
        {
            PacienteId = dto.PacienteId,
            DataHora = Agendamento.ParaUtc(dto.DataHora!.Value),
            Status = dto.Status
        };

        await _repository.Adicionar(agendamento);
        await Sincronizar(agendamento.Id);
        return agendamento.Id;
    }

    public async Task Atualizar(int id, AgendamentoDTO dto)
    {
        await using (var transacao = await _repository.IniciarTransacao())
        {
            var agendamento = await BuscarSemRegistro(id);
            await ValidarPaciente(dto.PacienteId);

            agendamento.PacienteId = dto.PacienteId;
            agendamento.DataHora = Agendamento.ParaUtc(dto.DataHora!.Value);
            agendamento.Status = dto.Status;
            agendamento.Sincronizado = false;

            await _repository.Atualizar();
            await transacao.CommitAsync();
        }
        await Sincronizar(id);
    }

    public async Task<bool> Sincronizar(int id)
    {
        if (!_google.Configurado) return false;

        try
        {
            var novo = await _repository.PrepararEvento(id);
            await using var transacao = await _repository.IniciarTransacao();
            var item = await _repository.BuscarParaAlteracao(id);
            if (item == null || item.Sincronizado) return item != null;

            if (item.Status == StatusAgendamento.Cancelado)
            {
                if (item.GoogleEventId != null && !await _google.Remover(item.GoogleEventId))
                    return false;

                item.GoogleEventId = null;
            }
            else if (item.GoogleEventId == null || !await _google.Enviar(item, novo))
            {
                return false;
            }

            item.Sincronizado = true;
            await _repository.Atualizar();
            await transacao.CommitAsync();
            return true;
        }
        catch (Exception ex)
        {
            // O agendamento local já foi gravado. Não induzir o usuário a criá-lo de novo.
            _logger.LogWarning("Sincronização pendente para o agendamento {Id} ({Tipo}).", id, ex.GetType().Name);
            return false;
        }
    }

    public async Task Deletar(int id)
    {
        await using var transacao = await _repository.IniciarTransacao();
        var agendamento = await BuscarSemRegistro(id);
        if (agendamento.GoogleEventId != null && !await _google.Remover(agendamento.GoogleEventId))
            throw new ConstraintException("O Google não confirmou a remoção. O agendamento foi mantido. Tente novamente.");

        await _repository.Deletar(agendamento);
        await transacao.CommitAsync();
    }

    private async Task<Agendamento> BuscarSemRegistro(int id)
    {
        var agendamento = await _repository.BuscarParaAlteracao(id)
            ?? throw new KeyNotFoundException("Agendamento não encontrado.");

        if (await _repository.TemRegistro(id))
            throw new ConstraintException("O agendamento possui uma sessão registrada e não pode ser alterado ou excluído.");

        return agendamento;
    }

    private async Task ValidarPaciente(int id)
    {
        if (await _pacientes.Buscar(id) == null)
            throw new KeyNotFoundException("Paciente não encontrado.");
    }
}
