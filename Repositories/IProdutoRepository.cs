using VinheriaEstoque.Models;

namespace VinheriaEstoque.Repositories;

/// <summary>Contrato do módulo de persistência: as operações de CRUD do estoque.</summary>
public interface IProdutoRepository
{
    // CREATE
    Produto Cadastrar(Produto produto);

    // READ
    List<Produto> ListarTodos();
    Produto? BuscarPorId(int id);
    List<Produto> Buscar(string termo);
    List<Produto> ListarEstoqueBaixo(int minimo = 5);
    decimal ValorTotalEstoque();

    // UPDATE
    void Atualizar(Produto produto);
    void MovimentarEstoque(int id, int quantidade);

    // DELETE
    bool Excluir(int id);
}
