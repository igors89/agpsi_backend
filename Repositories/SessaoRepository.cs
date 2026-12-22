using Microsoft.EntityFrameworkCore;
using agpsi_backend.Data;
using agpsi_backend.DTOs;
using agpsi_backend.Models;

namespace agpsi_backend.Repositories;

public class SessaoRepository : ISessaoRepository
{
    private readonly AppDbContext _context;

    public SessaoRepository(AppDbContext context)
    {
        _context = context;
    }

    // O filtro vale para o histórico e as operações da ficha, sem ocultar o vínculo na agenda.
    private IQueryable<Sessao> SessoesAtivas() =>
        _context.Sessoes.Where(s => s.ArquivadaEmUtc == null);

    private IQueryable<SessaoRespostaDTO> Consulta()
    {
        return SessoesAtivas().AsNoTracking()
            .Select(s => new SessaoRespostaDTO
            {
                Id = s.Id,
                AgendamentoId = s.AgendamentoId,
                PacienteId = s.Agendamento!.PacienteId,
                DataHoraUtc = s.Agendamento.DataHora,
                Registro = s.Registro
            });
    }

    public Task<List<SessaoRespostaDTO>> ListarPorPaciente(int pacienteId) =>
        Consulta().Where(s => s.PacienteId == pacienteId)
            .OrderByDescending(s => s.DataHoraUtc).ThenByDescending(s => s.Id).ToListAsync();

    public Task<SessaoRespostaDTO?> Buscar(int id) =>
        Consulta().SingleOrDefaultAsync(s => s.Id == id);

    public Task<Sessao?> BuscarParaAlteracao(int id) =>
        SessoesAtivas().SingleOrDefaultAsync(s => s.Id == id);

    public async Task Adicionar(Sessao sessao)
    {
        _context.Sessoes.Add(sessao);
        await _context.SaveChangesAsync();
    }

    public async Task Atualizar()
    {
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new KeyNotFoundException("A ficha já foi arquivada ou não está mais disponível.");
        }
    }
}
