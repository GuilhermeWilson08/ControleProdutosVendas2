using ControleProdutosVendas2.Negocio.Entidades;

namespace ControleProdutosVendas2.Negocio.Interfaces;

public interface IProdutoRepository
{
    Task<List<Produto>> ListarAsync();

    Task<Produto?> ObterPorIdAsync(int id);

    Task<bool> CodigoBarrasExisteAsync(
        string codigoBarras,
        int? ignorarId = null
    );

    Task AdicionarAsync(Produto produto);

    Task AtualizarAsync(Produto produto);

    Task<bool> ExcluirAsync(int id);
}