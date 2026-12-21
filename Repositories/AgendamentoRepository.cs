using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using agpsi_backend.Data;
using agpsi_backend.DTOs;
using agpsi_backend.Models;

namespace agpsi_backend.Repositories;

public class AgendamentoRepository : IAgendamentoRepository
{
    private readonly AppDbContext _context;

    public AgendamentoRepository(AppDbContext context)
    {
        _context = context;
    }

    private IQueryable<AgendamentoRespostaDTO> Consulta()
    {
        return _context.Agendamentos.AsNoTracking()
            .Select(a => new AgendamentoRespostaDTO
            {
                Id = a.Id,
                PacienteId = a.PacienteId,
                DataHoraUtc = a.DataHora,
                Status = a.Status,
                TemRegistro = a.Sessao != null
            });
    }

    public Task<List<AgendamentoRespostaDTO>> Listar(int? pacienteId, bool pendentes)
    {
        var consulta = Consulta();

        if (pacienteId.HasValue)
            consulta = consulta.Where(a => a.PacienteId == pacienteId);

        if (pendentes)
            consulta = consulta.Where(a => !a.TemRegistro &&
                a.Status != StatusAgendamento.Cancelado && a.DataHoraUtc <= DateTime.UtcNow);

        return consulta.OrderByDescending(a => a.DataHoraUtc).ThenByDescending(a => a.Id).ToListAsync();
    }

    public Task<AgendamentoRespostaDTO?> Buscar(int id) =>
        Consulta().SingleOrDefaultAsync(a => a.Id == id);

    public async Task Adicionar(Agendamento agendamento)
    {
        _context.Agendamentos.Add(agendamento);
        await _context.SaveChangesAsync();
    }

    public Task<IDbContextTransaction> IniciarTransacao() =>
        _context.Database.BeginTransactionAsync();

    // Serializa a remarcação e o registro da sessão do mesmo atendimento.
    public Task<Agendamento?> BuscarParaAlteracao(int id) =>
        _context.Agendamentos
            .FromSql($"SELECT * FROM \"Agendamentos\" WHERE \"Id\" = {id} FOR UPDATE")
            .SingleOrDefaultAsync();

    public Task<bool> TemRegistro(int id) =>
        _context.Sessoes.AnyAsync(s => s.AgendamentoId == id);

    public Task Atualizar() => _context.SaveChangesAsync();

    public async Task Deletar(Agendamento agendamento)
    {
        _context.Agendamentos.Remove(agendamento);
        await _context.SaveChangesAsync();
    }
}
