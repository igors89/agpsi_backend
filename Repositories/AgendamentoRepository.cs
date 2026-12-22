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
                Sincronizado = a.Sincronizado,
                TemRegistro = a.Sessao != null,
                TemRegistroArquivado = a.Sessao != null && a.Sessao.ArquivadaEmUtc != null
            });
    }

    public Task<List<AgendamentoRespostaDTO>> Listar(int? pacienteId, bool pendentes, DateOnly? mes)
    {
        var consulta = Consulta();

        if (pacienteId.HasValue)
            consulta = consulta.Where(a => a.PacienteId == pacienteId);

        if (mes.HasValue)
        {
            var primeiroDia = new DateTime(mes.Value.Year, mes.Value.Month, 1);
            var inicio = Agendamento.ParaUtc(primeiroDia);
            var fim = Agendamento.ParaUtc(primeiroDia.AddMonths(1));
            consulta = consulta.Where(a => a.DataHoraUtc >= inicio && a.DataHoraUtc < fim);
        }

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

    // A ficha arquivada continua ocupando o único registro permitido para o agendamento.
    public Task<bool> TemRegistro(int id) =>
        _context.Sessoes.AnyAsync(s => s.AgendamentoId == id);

    public async Task<bool> PrepararEvento(int id)
    {
        // Persiste o ID antes da chamada externa, inclusive para agendamentos antigos.
        var idEvento = Guid.NewGuid().ToString("N");
        var criados = await _context.Agendamentos
            .Where(a => a.Id == id && a.GoogleEventId == null && a.Status != StatusAgendamento.Cancelado)
            .ExecuteUpdateAsync(s => s.SetProperty(a => a.GoogleEventId, idEvento));

        // A gravação anterior e o ExecuteUpdate não devem mascarar a releitura com FOR UPDATE.
        var local = _context.Agendamentos.Local.FindEntry(id);
        if (local != null) local.State = EntityState.Detached;
        return criados > 0;
    }

    public Task Atualizar() => _context.SaveChangesAsync();

    public async Task Deletar(Agendamento agendamento)
    {
        _context.Agendamentos.Remove(agendamento);
        await _context.SaveChangesAsync();
    }
}
