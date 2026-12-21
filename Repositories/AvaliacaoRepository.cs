using Microsoft.EntityFrameworkCore;
using agpsi_backend.Data;
using agpsi_backend.Models;

namespace agpsi_backend.Repositories;

public class AvaliacaoRepository : IAvaliacaoRepository
{
    private readonly AppDbContext _context;

    public AvaliacaoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Avaliacao>> Listar() => await _context.Avaliacoes.ToListAsync();
    
    public async Task<Avaliacao?> Buscar(int id) => await _context.Avaliacoes.FindAsync(id);

    public async Task Adicionar(Avaliacao avaliacao)
    {
        await _context.Avaliacoes.AddAsync(avaliacao);
        await _context.SaveChangesAsync();
    }

    public async Task Update(Avaliacao avaliacao)
    {
        _context.Avaliacoes.Update(avaliacao);
        await _context.SaveChangesAsync();
    }

    public async Task Delete(Avaliacao avaliacao)
    {
        _context.Avaliacoes.Remove(avaliacao);
        await _context.SaveChangesAsync();
    }
}