using AchadosPerdidos.Models;
using Microsoft.EntityFrameworkCore;

namespace AchadosPerdidos.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Objeto> Objetos => Set<Objeto>();
    public DbSet<SolicitacaoRetirada> Solicitacoes => Set<SolicitacaoRetirada>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Usuario>().HasIndex(u => u.Email).IsUnique();
        mb.Entity<Usuario>().HasIndex(u => u.NumeroRegistro).IsUnique();

        // Evita múltiplos caminhos de exclusão em cascata
        mb.Entity<SolicitacaoRetirada>()
            .HasOne(s => s.Solicitante)
            .WithMany()
            .HasForeignKey(s => s.SolicitanteId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
