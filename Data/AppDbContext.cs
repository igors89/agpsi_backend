using Microsoft.EntityFrameworkCore;
using minhaapi.Models;

namespace minhaapi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    public DbSet<User> Users { get; set; }
    public DbSet<Avaliacao> Avaliacoes { get; set; }
    public DbSet<Paciente> Pacientes { get; set; }
    public DbSet<Agendamento> Agendamentos { get; set; }
    public DbSet<Sessao> Sessoes { get; set; }

}