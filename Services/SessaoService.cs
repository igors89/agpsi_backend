using System.Data;
using agpsi_backend.DTOs;
using agpsi_backend.Models;
using agpsi_backend.Repositories;

namespace agpsi_backend.Services;

public class SessaoService : ISessaoService
{
    private readonly ISessaoRepository _repository;
    private readonly IAgendamentoRepository _agendamentos;
    private readonly IPacienteRepository _pacientes;

    public SessaoService(ISessaoRepository repository, IAgendamentoRepository agendamentos,
        IPacienteRepository pacientes)
    {
        _repository = repository;
        _agendamentos = agendamentos;
        _pacientes = pacientes;
    }

    public async Task<List<SessaoRespostaDTO>> ListarPorPaciente(int pacienteId)
    {
        if (await _pacientes.Buscar(pacienteId) == null)
            throw new KeyNotFoundException("Paciente não encontrado.");

        return await _repository.ListarPorPaciente(pacienteId);
    }

    public async Task<SessaoRespostaDTO> Buscar(int id) =>
        await _repository.Buscar(id) ?? throw new KeyNotFoundException("Sessão não encontrada.");

    public async Task<int> Criar(SessaoDTO dto)
    {
        await using var transacao = await _agendamentos.IniciarTransacao();
        var agendamento = await _agendamentos.BuscarParaAlteracao(dto.AgendamentoId)
            ?? throw new KeyNotFoundException("Agendamento não encontrado.");

        if (await _agendamentos.TemRegistro(agendamento.Id))
            throw new ConstraintException("Este agendamento já possui uma ficha. Mesmo arquivada, ela mantém o vínculo com o atendimento.");

        if (agendamento.Status == StatusAgendamento.Cancelado)
            throw new ConstraintException("O agendamento foi cancelado.");

        if (agendamento.DataHora > DateTime.UtcNow)
            throw new ConstraintException("O atendimento ainda não começou.");

        var sessao = new Sessao
        {
            AgendamentoId = agendamento.Id,
            Registro = dto.Registro.Trim()
        };

        // Os dois repositórios usam o mesmo DbContext e gravam as alterações em conjunto.
        agendamento.Status = StatusAgendamento.Realizado;
        await _repository.Adicionar(sessao);
        await transacao.CommitAsync();
        return sessao.Id;
    }

    public async Task Atualizar(int id, SessaoDTO dto)
    {
        var sessao = await _repository.BuscarParaAlteracao(id)
            ?? throw new KeyNotFoundException("Sessão não encontrada.");

        if (dto.AgendamentoId != sessao.AgendamentoId)
            throw new ConstraintException("Não é possível transferir a sessão para outro agendamento.");

        sessao.Registro = dto.Registro.Trim();
        await _repository.Atualizar();
    }

    public async Task Arquivar(int id)
    {
        var sessao = await _repository.BuscarParaAlteracao(id)
            ?? throw new KeyNotFoundException("Sessão não encontrada ou já arquivada.");

        sessao.ArquivadaEmUtc = DateTime.UtcNow;
        await _repository.Atualizar();
    }
}
