using Microsoft.EntityFrameworkCore;
using PreEnrolement.Api.Models;

namespace PreEnrolement.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<DossierPreenrolement> Dossiers => Set<DossierPreenrolement>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DossierPreenrolement>(entity =>
        {
            entity.HasIndex(d => d.CodeDossier).IsUnique();
            entity.HasIndex(d => d.IdentifiantUnique).IsUnique();
        });
    }
}