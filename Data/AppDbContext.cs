using Microsoft.EntityFrameworkCore;
using agpsi_backend.Models;

namespace agpsi_backend.Data;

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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Agendamento>()
            .HasOne(a => a.Paciente)
            .WithMany(p => p.Agendamentos)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Sessao>()
            .HasOne(s => s.Agendamento)
            .WithOne(a => a.Sessao)
            .HasForeignKey<Sessao>(s => s.AgendamentoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Agendamento>()
            .ToTable(t => t.HasCheckConstraint("CK_Agendamentos_Status",
                "\"Status\" IN ('agendado', 'realizado', 'cancelado')"));
    }
}
