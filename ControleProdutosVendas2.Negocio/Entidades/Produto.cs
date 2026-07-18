using System.ComponentModel.DataAnnotations;

namespace ControleProdutosVendas2.Negocio.Entidades;

public class Produto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome do produto é obrigatório.")]
    [StringLength(
        100,
        MinimumLength = 2,
        ErrorMessage = "O nome deve conter entre 2 e 100 caracteres."
    )]
    [Display(Name = "Nome do produto")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O código de barras é obrigatório.")]
    [StringLength(
        50,
        ErrorMessage = "O código de barras deve possuir no máximo 50 caracteres."
    )]
    [RegularExpression(
        @"^[0-9]+$",
        ErrorMessage = "O código de barras deve conter somente números."
    )]
    [Display(Name = "Código de barras")]
    public string CodigoBarras { get; set; } = string.Empty;

    [Range(
        0.01,
        999999999.99,
        ErrorMessage = "O preço deve ser maior que zero."
    )]
    [Display(Name = "Preço unitário")]
    public decimal PrecoUnitario { get; set; }

    [Range(
        0,
        int.MaxValue,
        ErrorMessage = "A quantidade em estoque não pode ser negativa."
    )]
    [Display(Name = "Quantidade em estoque")]
    public int QuantidadeEstoque { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Data de validade")]
    public DateTime DataValidade { get; set; } = DateTime.Today.AddMonths(6);
}