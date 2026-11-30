using Microsoft.EntityFrameworkCore;
using VinheriaEstoque.Data;
using VinheriaEstoque.Models;

namespace VinheriaEstoque.Repositories;

/// <summary>
/// Implementação do CRUD com Entity Framework Core.
/// Valida as regras de negócio antes de gravar no banco.
/// </summary>
public class ProdutoRepository : IProdutoRepository
{
    private readonly VinheriaContext _db;

    public ProdutoRepository(VinheriaContext db) => _db = db;

    // ===================== CREATE =====================
    public Produto Cadastrar(Produto produto)
    {
        Validar(produto);
        if (_db.Produtos.Any(p => p.Nome.ToLower() == produto.Nome.ToLower()))
            throw new InvalidOperationException($"Já existe um produto com o nome \"{produto.Nome}\".");

        _db.Produtos.Add(produto);
        _db.SaveChanges();            // INSERT INTO produtos ...
        return produto;               // o Id gerado já vem preenchido
    }

    // ===================== READ =======================
    public List<Produto> ListarTodos() =>
        _db.Produtos.AsNoTracking().OrderBy(p => p.Nome).ToList();

    public Produto? BuscarPorId(int id) => _db.Produtos.Find(id);

    public List<Produto> Buscar(string termo)
    {
        var t = $"%{termo.Trim()}%";
        return _db.Produtos.AsNoTracking()
            .Where(p => EF.Functions.Like(p.Nome, t) || EF.Functions.Like(p.Tipo, t))
            .OrderBy(p => p.Nome)
            .ToList();
    }

    public List<Produto> ListarEstoqueBaixo(int minimo = 5) =>
        _db.Produtos.AsNoTracking()
            .Where(p => p.Ativo && p.Estoque <= minimo)
            .OrderBy(p => p.Estoque)
            .ToList();

    public decimal ValorTotalEstoque() =>
        // SQLite não soma decimal no banco, então a soma é feita em memória
        _db.Produtos.AsNoTracking().Where(p => p.Ativo).AsEnumerable().Sum(p => p.ValorEmEstoque);

    // ===================== UPDATE =====================
    public void Atualizar(Produto produto)
    {
        Validar(produto);
        var existente = _db.Produtos.Find(produto.Id)
            ?? throw new KeyNotFoundException($"Produto #{produto.Id} não encontrado.");

        if (_db.Produtos.Any(p => p.Id != produto.Id && p.Nome.ToLower() == produto.Nome.ToLower()))
            throw new InvalidOperationException($"Já existe outro produto com o nome \"{produto.Nome}\".");

        _db.Entry(existente).CurrentValues.SetValues(produto);
        _db.SaveChanges();            // UPDATE produtos SET ...
    }

    /// <summary>Entrada (quantidade positiva) ou saída (negativa) de estoque.</summary>
    public void MovimentarEstoque(int id, int quantidade)
    {
        var produto = _db.Produtos.Find(id)
            ?? throw new KeyNotFoundException($"Produto #{id} não encontrado.");
        if (produto.Estoque + quantidade < 0)
            throw new InvalidOperationException(
                $"Estoque insuficiente: há {produto.Estoque} un. de \"{produto.Nome}\".");

        produto.Estoque += quantidade;
        _db.SaveChanges();
    }

    // ===================== DELETE =====================
    public bool Excluir(int id)
    {
        var produto = _db.Produtos.Find(id);
        if (produto is null) return false;
        _db.Produtos.Remove(produto);
        _db.SaveChanges();            // DELETE FROM produtos WHERE id = ...
        return true;
    }

    private static void Validar(Produto p)
    {
        if (string.IsNullOrWhiteSpace(p.Nome)) throw new ArgumentException("Informe o nome do produto.");
        if (string.IsNullOrWhiteSpace(p.Tipo)) throw new ArgumentException("Informe o tipo do produto.");
        if (p.Preco <= 0) throw new ArgumentException("O preço deve ser maior que zero.");
        if (p.Estoque < 0) throw new ArgumentException("O estoque não pode ser negativo.");
    }
}
