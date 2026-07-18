using ControleProdutosVendas2.Negocio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace ControleProdutosVendas2.Dados.Contexto;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Produto> Produtos => Set<Produto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Produto>(entidade =>
        {
            entidade.ToTable("Produtos");

            entidade.HasKey(produto => produto.Id);

            entidade.Property(produto => produto.Nome)
                .HasMaxLength(100)
                .IsRequired();

            entidade.Property(produto => produto.CodigoBarras)
                .HasMaxLength(50)
                .IsRequired();

            entidade.HasIndex(produto => produto.CodigoBarras)
                .IsUnique();

            entidade.Property(produto => produto.PrecoUnitario)
                .HasPrecision(18, 2)
                .IsRequired();

            entidade.Property(produto => produto.QuantidadeEstoque)
                .IsRequired();

            entidade.Property(produto => produto.DataValidade)
                .HasColumnType("date")
                .IsRequired();
        });
    }
}