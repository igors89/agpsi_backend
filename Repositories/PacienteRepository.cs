using Microsoft.EntityFrameworkCore;
using agpsi_backend.Data;
using agpsi_backend.Models;

namespace agpsi_backend.Repositories;

public class PacienteRepository : IPacienteRepository
{
    private readonly AppDbContext _context;

    public PacienteRepository(AppDbContext context)
    {
      _context = context;
    }

    public async Task<IEnumerable<Paciente>> Listar()
    { 
        return await _context.Pacientes
            .AsNoTracking()
        .ToListAsync();
    }
    
    public async Task<Paciente?> Buscar(int id) => await _context.Pacientes.FindAsync(id);

    public async Task Adicionar(Paciente paciente)
    {
        await _context.Pacientes.AddAsync(paciente);
        await _context.SaveChangesAsync();
    }

    public async Task Update(Paciente paciente)
    {
        _context.Pacientes.Update(paciente);
        await _context.SaveChangesAsync();
    }

    public Task<bool> TemAgendamentos(int id) =>
        _context.Agendamentos.AnyAsync(a => a.PacienteId == id);

    public async Task Delete(Paciente paciente)
    {
        _context.Pacientes.Remove(paciente);
        await _context.SaveChangesAsync();
    }
}
