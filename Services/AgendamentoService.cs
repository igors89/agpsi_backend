using System.Data;
using agpsi_backend.DTOs;
using agpsi_backend.Models;
using agpsi_backend.Repositories;

namespace agpsi_backend.Services;

public class AgendamentoService : IAgendamentoService
{
    private readonly IAgendamentoRepository _repository;
    private readonly IPacienteRepository _pacientes;

    public AgendamentoService(IAgendamentoRepository repository, IPacienteRepository pacientes)
    {
        _repository = repository;
        _pacientes = pacientes;
    }

    public async Task<List<AgendamentoRespostaDTO>> Listar(int? pacienteId = null, bool pendentes = false)
    {
        if (pacienteId.HasValue)
            await ValidarPaciente(pacienteId.Value);

        return await _repository.Listar(pacienteId, pendentes);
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
        return agendamento.Id;
    }

    public async Task Atualizar(int id, AgendamentoDTO dto)
    {
        await using var transacao = await _repository.IniciarTransacao();
        var agendamento = await BuscarSemRegistro(id);
        await ValidarPaciente(dto.PacienteId);

        agendamento.PacienteId = dto.PacienteId;
        agendamento.DataHora = Agendamento.ParaUtc(dto.DataHora!.Value);
        agendamento.Status = dto.Status;

        await _repository.Atualizar();
        await transacao.CommitAsync();
    }

    public async Task Deletar(int id)
    {
        await using var transacao = await _repository.IniciarTransacao();
        var agendamento = await BuscarSemRegistro(id);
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
