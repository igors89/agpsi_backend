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

    private IQueryable<SessaoRespostaDTO> Consulta()
    {
        return _context.Sessoes.AsNoTracking()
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
        _context.Sessoes.SingleOrDefaultAsync(s => s.Id == id);

    public async Task Adicionar(Sessao sessao)
    {
        _context.Sessoes.Add(sessao);
        await _context.SaveChangesAsync();
    }

    public Task Atualizar() => _context.SaveChangesAsync();
}
