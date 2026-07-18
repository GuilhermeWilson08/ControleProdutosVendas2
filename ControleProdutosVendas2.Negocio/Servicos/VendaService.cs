using ControleProdutosVendas2.Negocio.DTOs;
using ControleProdutosVendas2.Negocio.Interfaces;

namespace ControleProdutosVendas2.Negocio.Servicos;

public class VendaService
{
    private readonly IProdutoRepository _produtoRepository;

    public VendaService(IProdutoRepository produtoRepository)
    {
        _produtoRepository = produtoRepository;
    }

    public async Task<ResultadoVenda> RealizarVendaAsync(
        int produtoId,
        int quantidade)
    {
        if (produtoId <= 0)
        {
            return ResultadoVenda.CriarFalha(
                "Selecione um produto."
            );
        }

        if (quantidade <= 0)
        {
            return ResultadoVenda.CriarFalha(
                "A quantidade deve ser maior que zero."
            );
        }

        var produto =
            await _produtoRepository.ObterPorIdAsync(produtoId);

        if (produto is null)
        {
            return ResultadoVenda.CriarFalha(
                "O produto selecionado não foi encontrado."
            );
        }

        if (produto.QuantidadeEstoque <= 0)
        {
            return ResultadoVenda.CriarFalha(
                "O produto está sem estoque."
            );
        }

        if (quantidade > produto.QuantidadeEstoque)
        {
            return ResultadoVenda.CriarFalha(
                $"Estoque insuficiente. Estoque disponível: " +
                $"{produto.QuantidadeEstoque}."
            );
        }

        var valorTotal =
            produto.PrecoUnitario * quantidade;

        produto.QuantidadeEstoque -= quantidade;

        await _produtoRepository.AtualizarAsync(produto);

        return ResultadoVenda.CriarSucesso(
            "Venda realizada com sucesso.",
            valorTotal,
            produto.QuantidadeEstoque
        );
    }
}