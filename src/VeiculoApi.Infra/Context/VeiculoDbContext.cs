using Microsoft.EntityFrameworkCore;
using VeiculoApi.Domain.Entidades;

namespace VeiculoApi.Infra.Context;

public class VeiculoDbContext : DbContext
{
    public VeiculoDbContext(DbContextOptions<VeiculoDbContext> options) : base(options)
    {
    }

    public DbSet<Veiculo> Veiculos { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Veiculo>(entity =>
        {
            entity.HasKey(v => v.Id);
            entity.Property(v => v.Descricao).IsRequired();
            entity.Property(v => v.Modelo).IsRequired();
            entity.Property(v => v.Marca).IsRequired();
            entity.Property(v => v.Opcionais);
            entity.Property(v => v.Valor).HasPrecision(18, 2);
        });
    }
}
