# Vinheria Agnello – Estoque em C#

Módulo de persistência do estoque da Vinheria Agnello em C# (.NET 10),
com Entity Framework Core e SQLite (banco local em arquivo).

## Estrutura

| Pasta/arquivo | Papel |
|---|---|
| `Models/Produto.cs` | Entidade Produto (tabela `produtos`) |
| `Data/VinheriaContext.cs` | Conexão com o banco SQLite (DbContext) |
| `Repositories/IProdutoRepository.cs` | Contrato do CRUD |
| `Repositories/ProdutoRepository.cs` | CRUD com as regras de negócio |
| `Program.cs` | Menu interativo e modo demonstração |

## Como executar

```bash
dotnet run -- demo   # executa todo o CRUD automaticamente
dotnet run           # menu interativo
```

## Módulo relacionado

O mesmo estoque também foi implementado como app Android (Kotlin + Room):
[vinheria-estoque-android](https://github.com/KellyReisLee/vinheria-estoque-android)
