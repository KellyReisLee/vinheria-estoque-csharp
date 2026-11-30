using Microsoft.EntityFrameworkCore;
using VinheriaEstoque.Models;

namespace VinheriaEstoque.Data;

/// <summary>
/// Contexto do Entity Framework: representa a conexão com o banco local
/// "vinheria_estoque.db" (SQLite) e a tabela de produtos.
/// </summary>
public class VinheriaContext : DbContext
{
    private readonly string _caminhoBanco;

    public VinheriaContext(string caminhoBanco = "vinheria_estoque.db")
    {
        _caminhoBanco = caminhoBanco;
    }

    public DbSet<Produto> Produtos => Set<Produto>();

    protected override void OnConfiguring(DbContextOptionsBuilder options) =>
        options.UseSqlite($"Data Source={_caminhoBanco}");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var produto = modelBuilder.Entity<Produto>();

        // Não deixa cadastrar dois produtos com o mesmo nome
        produto.HasIndex(p => p.Nome).IsUnique();

        // Regras também no banco (iguais às do PostgreSQL do sistema web)
        produto.ToTable(t =>
        {
            t.HasCheckConstraint("ck_produtos_preco_positivo", "preco > 0");
            t.HasCheckConstraint("ck_produtos_estoque_valido", "estoque >= 0");
        });
    }
}
