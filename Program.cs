using System.Globalization;
using System.Text;
using VinheriaEstoque.Data;
using VinheriaEstoque.Models;
using VinheriaEstoque.Repositories;

// Módulo de persistência em C# – Sistema de Estoque da Vinheria Agnello
//   dotnet run          -> menu interativo
//   dotnet run -- demo  -> executa todas as operações de CRUD automaticamente (para os prints)

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("pt-BR");
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("pt-BR");

bool modoDemo = args.Contains("demo");
using var db = new VinheriaContext(modoDemo ? "vinheria_demo.db" : "vinheria_estoque.db");
if (modoDemo) db.Database.EnsureDeleted();   // a demonstração começa sempre do zero
db.Database.EnsureCreated();                 // cria o arquivo .db e a tabela, se não existirem

IProdutoRepository repo = new ProdutoRepository(db);

if (modoDemo) { Demo.Executar(repo); return; }

CarregarExemplosSeVazio(repo);

while (true)
{
    Console.WriteLine();
    Console.WriteLine("===== VINHERIA AGNELLO · ESTOQUE (C# + EF Core + SQLite) =====");
    Console.WriteLine("1) Listar produtos        2) Cadastrar produto");
    Console.WriteLine("3) Buscar por nome/tipo   4) Atualizar produto");
    Console.WriteLine("5) Entrada/saída estoque  6) Excluir produto");
    Console.WriteLine("7) Relatório do estoque   0) Sair");
    Console.Write("Opção: ");
    var opcao = Console.ReadLine()?.Trim();

    try
    {
        switch (opcao)
        {
            case "1": Tela.Imprimir(repo.ListarTodos()); break;
            case "2":
                var novo = repo.Cadastrar(LerProduto(new Produto()));
                Console.WriteLine($"✔ Produto cadastrado com id {novo.Id}.");
                break;
            case "3": Tela.Imprimir(repo.Buscar(Ler("Termo de busca"))); break;
            case "4":
                var atual = repo.BuscarPorId(LerInt("Id do produto"))
                    ?? throw new KeyNotFoundException("Produto não encontrado.");
                Console.WriteLine("(Enter mantém o valor atual)");
                repo.Atualizar(LerProduto(Copiar(atual)));
                Console.WriteLine("✔ Produto atualizado.");
                break;
            case "5":
                repo.MovimentarEstoque(LerInt("Id do produto"), LerInt("Quantidade (+entrada / -saída)"));
                Console.WriteLine("✔ Estoque movimentado.");
                break;
            case "6":
                Console.WriteLine(repo.Excluir(LerInt("Id do produto")) ? "✔ Produto excluído." : "Produto não encontrado.");
                break;
            case "7": Tela.Relatorio(repo); break;
            case "0": return;
            default: Console.WriteLine("Opção inválida."); break;
        }
    }
    catch (Exception e)
    {
        Console.WriteLine($"✖ {e.Message}");
    }
}

// ----------------------------------------------------------------- funções auxiliares
static Produto Copiar(Produto p) => new()
{
    Id = p.Id, Nome = p.Nome, Tipo = p.Tipo, Origem = p.Origem, Descricao = p.Descricao,
    Preco = p.Preco, Estoque = p.Estoque, Ativo = p.Ativo
};

static Produto LerProduto(Produto p)
{
    p.Nome = Ler("Nome", p.Nome);
    p.Tipo = Ler("Tipo (Tinto/Branco/Rosé/Espumante/Acessório)", p.Tipo);
    p.Origem = Ler("Origem", p.Origem);
    p.Descricao = Ler("Descrição", p.Descricao);
    p.Preco = decimal.Parse(Ler("Preço", p.Preco > 0 ? p.Preco.ToString() : null).Replace('.', ','));
    p.Estoque = int.Parse(Ler("Estoque", p.Estoque.ToString()));
    p.Ativo = Ler("Ativo? (s/n)", p.Ativo ? "s" : "n").StartsWith("s", StringComparison.OrdinalIgnoreCase);
    return p;
}

static string Ler(string rotulo, string? atual = null)
{
    Console.Write(atual is null ? $"{rotulo}: " : $"{rotulo} [{atual}]: ");
    var texto = Console.ReadLine();
    return string.IsNullOrWhiteSpace(texto) ? atual ?? string.Empty : texto.Trim();
}

static int LerInt(string rotulo) => int.Parse(Ler(rotulo));

static void CarregarExemplosSeVazio(IProdutoRepository repo)
{
    if (repo.ListarTodos().Count > 0) return;
    foreach (var p in Demo.Exemplos()) repo.Cadastrar(p);
}

/// <summary>Roteiro automático que demonstra cada operação do CRUD.</summary>
static class Demo
{
    public static List<Produto> Exemplos() => new()
    {
        new() { Nome = "Casa Valduga Gran Reserva Merlot", Tipo = "Tinto", Origem = "Brasil", Preco = 149.90m, Estoque = 18,
                Descricao = "Merlot da Serra Gaúcha, 12 meses em carvalho." },
        new() { Nome = "Catena Malbec", Tipo = "Tinto", Origem = "Argentina", Preco = 189.00m, Estoque = 12,
                Descricao = "Malbec de Mendoza, frutado e macio." },
        new() { Nome = "Quinta da Aveleda Vinho Verde", Tipo = "Branco", Origem = "Portugal", Preco = 79.90m, Estoque = 30 },
        new() { Nome = "Chandon Brut Rosé", Tipo = "Espumante", Origem = "Brasil", Preco = 119.90m, Estoque = 4 },
        new() { Nome = "Saca-rolhas Sommelier", Tipo = "Acessório", Origem = "Itália", Preco = 59.90m, Estoque = 25 },
    };

    public static void Executar(IProdutoRepository repo)
    {
        Titulo("1. CREATE – cadastrando produtos");
        foreach (var p in Exemplos())
        {
            repo.Cadastrar(p);
            Console.WriteLine($"✔ Cadastrado #{p.Id}: {p.Nome}");
        }

        Titulo("2. READ – listando todos os produtos");
        Tela.Imprimir(repo.ListarTodos());

        Titulo("3. READ – buscando por \"tinto\"");
        Tela.Imprimir(repo.Buscar("tinto"));

        Titulo("4. UPDATE – reajustando o preço do Catena Malbec para R$ 199,00");
        var malbec = repo.Buscar("Catena").Single();
        malbec.Preco = 199.00m;
        repo.Atualizar(malbec);
        Console.WriteLine(repo.BuscarPorId(malbec.Id));

        Titulo("5. UPDATE – venda de 3 garrafas de Malbec e entrada de 6 de Chandon");
        repo.MovimentarEstoque(malbec.Id, -3);
        var chandon = repo.Buscar("Chandon").Single();
        repo.MovimentarEstoque(chandon.Id, +6);
        Console.WriteLine(repo.BuscarPorId(malbec.Id));
        Console.WriteLine(repo.BuscarPorId(chandon.Id));

        Titulo("6. Regras de negócio (o banco é protegido)");
        Tentar("Saída de 100 garrafas de Malbec", () => repo.MovimentarEstoque(malbec.Id, -100));
        Tentar("Cadastrar nome repetido", () => repo.Cadastrar(new Produto { Nome = "Catena Malbec", Tipo = "Tinto", Preco = 10 }));
        Tentar("Cadastrar preço zero", () => repo.Cadastrar(new Produto { Nome = "Teste", Tipo = "Tinto", Preco = 0 }));

        Titulo("7. DELETE – excluindo o Saca-rolhas Sommelier");
        var saca = repo.Buscar("Saca-rolhas").Single();
        Console.WriteLine(repo.Excluir(saca.Id) ? $"✔ Produto #{saca.Id} excluído." : "não encontrado");
        Tela.Imprimir(repo.ListarTodos());

        Titulo("8. Relatório final do estoque");
        Tela.Relatorio(repo);
        Console.WriteLine();
        Console.WriteLine($"Banco de dados gravado em: {Path.GetFullPath("vinheria_demo.db")}");
    }

    static void Titulo(string texto)
    {
        Console.WriteLine();
        Console.WriteLine($"=== {texto} ===");
    }

    static void Tentar(string descricao, Action acao)
    {
        try { acao(); Console.WriteLine($"{descricao}: permitido (inesperado)"); }
        catch (Exception e) { Console.WriteLine($"✖ {descricao}: bloqueado → {e.Message}"); }
    }
}

/// <summary>Funções de exibição usadas pelo menu e pela demonstração.</summary>
static class Tela
{
    public static void Imprimir(IEnumerable<Produto> produtos)
    {
        Console.WriteLine($"{"ID",-4} {"NOME",-34} {"TIPO",-10} {"ORIGEM",-10} {"PREÇO",10} {"ESTOQUE",8}  STATUS");
        Console.WriteLine(new string('-', 92));
        foreach (var p in produtos) Console.WriteLine(p);
    }

    public static void Relatorio(IProdutoRepository repo)
    {
        var todos = repo.ListarTodos();
        Console.WriteLine($"Produtos cadastrados: {todos.Count}");
        Console.WriteLine($"Unidades em estoque : {todos.Sum(p => p.Estoque)}");
        Console.WriteLine($"Valor total (ativos): {repo.ValorTotalEstoque():C}");
        var baixo = repo.ListarEstoqueBaixo();
        Console.WriteLine($"Estoque baixo (≤ 5) : {(baixo.Count == 0 ? "nenhum" : string.Join(", ", baixo.Select(p => $"{p.Nome} ({p.Estoque})")))}");
    }
}
