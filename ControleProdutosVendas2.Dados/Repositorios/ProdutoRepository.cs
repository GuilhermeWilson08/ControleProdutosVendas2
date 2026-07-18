using ControleProdutosVendas2.Dados.Contexto;
using ControleProdutosVendas2.Negocio.Entidades;
using ControleProdutosVendas2.Negocio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ControleProdutosVendas2.Dados.Repositorios;

public class ProdutoRepository : IProdutoRepository
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    public ProdutoRepository(
        IDbContextFactory<AppDbContext> contextFactory
    )
    {
        _contextFactory = contextFactory;
    }

    public async Task<List<Produto>> ListarAsync()
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        return await context.Produtos
            .AsNoTracking()
            .OrderBy(produto => produto.Nome)
            .ToListAsync();
    }

    public async Task<Produto?> ObterPorIdAsync(int id)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        return await context.Produtos
            .AsNoTracking()
            .FirstOrDefaultAsync(produto => produto.Id == id);
    }

    public async Task<bool> CodigoBarrasExisteAsync(
        string codigoBarras,
        int? ignorarId = null
    )
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var consulta = context.Produtos
            .AsNoTracking()
            .Where(produto =>
                produto.CodigoBarras == codigoBarras
            );

        if (ignorarId.HasValue)
        {
            consulta = consulta.Where(
                produto => produto.Id != ignorarId.Value
            );
        }

        return await consulta.AnyAsync();
    }

    public async Task AdicionarAsync(Produto produto)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        context.Produtos.Add(produto);

        await context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Produto produto)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        context.Produtos.Update(produto);

        await context.SaveChangesAsync();
    }

    public async Task<bool> ExcluirAsync(int id)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var produto = await context.Produtos.FindAsync(id);

        if (produto is null)
        {
            return false;
        }

        context.Produtos.Remove(produto);

        await context.SaveChangesAsync();

        return true;
    }
}