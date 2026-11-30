using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VinheriaEstoque.Models;

/// <summary>
/// Entidade Produto: cada objeto vira uma linha da tabela "produtos" do SQLite.
/// Mesmos campos da tabela "produtos" do sistema web da Vinheria Agnello.
/// </summary>
[Table("produtos")]
public class Produto
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required, MaxLength(150)]
    [Column("nome")]
    public string Nome { get; set; } = string.Empty;

    /// <summary>Tinto, Branco, Rosé, Espumante ou Acessório.</summary>
    [Required, MaxLength(50)]
    [Column("tipo")]
    public string Tipo { get; set; } = string.Empty;

    [MaxLength(80)]
    [Column("origem")]
    public string? Origem { get; set; }

    [Column("descricao")]
    public string? Descricao { get; set; }

    [Column("preco", TypeName = "decimal(10,2)")]
    public decimal Preco { get; set; }

    /// <summary>Quantidade de garrafas/unidades em estoque.</summary>
    [Column("estoque")]
    public int Estoque { get; set; }

    /// <summary>false = desativado: some da loja, mas o registro continua no banco.</summary>
    [Column("ativo")]
    public bool Ativo { get; set; } = true;

    [NotMapped]
    public decimal ValorEmEstoque => Preco * Estoque;

    public override string ToString() =>
        $"#{Id,-3} {Nome,-34} {Tipo,-10} {Origem ?? "-",-10} {Preco,10:C} {Estoque,5} un  {(Ativo ? "Ativo" : "Inativo")}";
}
