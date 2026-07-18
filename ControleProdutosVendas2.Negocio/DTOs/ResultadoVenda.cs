namespace ControleProdutosVendas2.Negocio.DTOs;

public class ResultadoVenda
{
    public bool Sucesso { get; init; }

    public string Mensagem { get; init; } = string.Empty;

    public decimal ValorTotal { get; init; }

    public int EstoqueRestante { get; init; }

    public static ResultadoVenda CriarFalha(string mensagem)
    {
        return new ResultadoVenda
        {
            Sucesso = false,
            Mensagem = mensagem
        };
    }

    public static ResultadoVenda CriarSucesso(
        string mensagem,
        decimal valorTotal,
        int estoqueRestante)
    {
        return new ResultadoVenda
        {
            Sucesso = true,
            Mensagem = mensagem,
            ValorTotal = valorTotal,
            EstoqueRestante = estoqueRestante
        };
    }
}