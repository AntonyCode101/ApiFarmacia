# Relacionamento 1 para muitos (Categoria e Produto)

Uma **Categoria** tem **vários Produtos**, e cada **Produto** tem **uma Categoria** (ou nenhuma).

Exemplo: a categoria "Analgésicos" tem os produtos Dipirona e Paracetamol.

---

## 1. O que foi feito

Arquivos novos:

- `Models/Categoria.cs`
- `Services/ICategoriaRepository.cs` e `Services/CategoriaRepository.cs`
- `Services/ICategoriaService.cs` e `Services/CategoriaService.cs`
- `Controllers/CategoriaController.cs`
- `Migrations/..._AdicionaCategoria.cs` e `.Designer.cs`

Linhas acrescentadas no que já existia (nada foi apagado):

- `Models/Produto.cs`: `CategoriaId` e `Categoria`
- `Data/AppDbContext.cs`: `DbSet<Categoria>` e `OnModelCreating`
- `Program.cs`: os 2 `AddScoped` da categoria
- `Services/ProdutoService.cs`: uma linha no atualizar, pra salvar o `CategoriaId`
- `ApiFarmacia.http`: as requisições de teste no final
- `Migrations/AppDbContextModelSnapshot.cs`: atualizado com a Categoria

---

## 2. Os models

**Categoria.cs**, o lado "1":

```csharp
public class Categoria
{
    [Key]
    public int Id {get; set;}
    [Required]
    public string Nome {get;set;} = string.Empty;

    public ICollection<Produto> Produtos {get;set;} = new List<Produto>();
}
```

A lista `Produtos` é a **propriedade de navegação**: são os produtos daquela categoria.

**Produto.cs**, o lado "muitos". Estas linhas foram acrescentadas:

```csharp
public int? CategoriaId {get;set;}
[JsonIgnore]
public Categoria? Categoria {get;set;}
```

- `CategoriaId` é a **chave estrangeira**, a coluna que fica no banco e guarda o id da categoria.
- `Categoria` é a navegação, o objeto categoria do produto.
- O `?` quer dizer que o produto pode ficar sem categoria (null).
- O `[JsonIgnore]` serve pra não entrar em loop no JSON. A categoria mostra os produtos, e se o produto mostrasse a categoria de novo ficaria categoria → produto → categoria → ... pra sempre.

---

## 3. A configuração no AppDbContext

```csharp
public DbSet<Categoria> Categorias => Set<Categoria>();

protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<Produto>()
        .HasOne(p => p.Categoria)
        .WithMany(c => c.Produtos)
        .HasForeignKey(p => p.CategoriaId)
        .OnDelete(DeleteBehavior.SetNull);
}
```

Lendo em português:

- `DbSet<Categoria>`: cria a tabela Categorias
- `HasOne`: o produto tem **uma** categoria
- `WithMany`: a categoria tem **muitos** produtos
- `HasForeignKey`: a ligação é feita pelo `CategoriaId`
- `OnDelete(SetNull)`: se apagar a categoria, os produtos **não são apagados**, só ficam sem categoria

---

## 4. A migration

A migration `AdicionaCategoria` mudou o banco assim:

- criou a tabela `Categorias` (Id, Nome)
- colocou a coluna `CategoriaId` na tabela `Produtos`
- criou a chave estrangeira `Produtos.CategoriaId -> Categorias.Id`

Ela já está aplicada no `farmacia.db`.

---

## 5. O Include

No `CategoriaRepository`:

```csharp
return await _contexto.Categorias
    .Include(c => c.Produtos)
    .FirstOrDefaultAsync(c => c.Id == id);
```

O `Include` fala pro EF: "traz a categoria **e os produtos dela** junto". Sem o `Include`, a lista `Produtos` vem vazia, porque o EF não busca a tabela relacionada sozinho.

---

## 6. Injeção de dependência

No `Program.cs` foram acrescentadas:

```csharp
builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();
builder.Services.AddScoped<ICategoriaService, CategoriaService>();
```

Assim o ASP.NET entrega o service pro controller e o repository pro service sozinho, sem usar `new`, igual já era com o Produto.

---

## 7. O caminho de cada requisição

A categoria segue o mesmo caminho do produto: **Controller → Service → Repository → AppDbContext → banco**.

### POST /api/Categorias, criar categoria

```json
{ "nome": "Analgésicos" }
```

1. **CategoriasController.PostCategoria** recebe o JSON e chama `_servico.CriarAsync(categoria)`.
2. **CategoriaService.CriarAsync**
   - Se o nome estiver vazio, devolve **400**.
   - Se estiver certo, chama `_repositorio.Adicionar(categoria)` e `await _repositorio.SalvarAsync()`.
3. **CategoriaRepository**: faz `Categorias.Add(...)` e `SaveChangesAsync()`.
4. O EF gera o `INSERT` e o banco cria o Id.
5. Volta **201 Created** com a categoria.

### POST /api/Produtos, criar produto dentro da categoria

```json
{ "nome": "Dipirona 500mg", "preco": 8.90, "quantidade": 50, "exigeReceita": false, "categoriaId": 1 }
```

O produto é salvo com `CategoriaId = 1`, e é isso que liga ele à categoria 1. Volta **201**.

### GET /api/Categorias/1, buscar categoria com os produtos

1. **CategoriasController.GetCategoria(1)** chama o service.
2. **CategoriaService.ObterAsync** repassa pro repository.
3. **CategoriaRepository.ObterAsync** usa o `Include(c => c.Produtos)` pra buscar a categoria e os produtos dela.
4. O EF faz o SELECT juntando as duas tabelas pelo `Produtos.CategoriaId = Categorias.Id`.
5. Se não achou, **404**. Se achou, **200**:

```json
{
  "id": 1,
  "nome": "Analgésicos",
  "produtos": [
    { "id": 1, "nome": "Dipirona 500mg", "preco": 8.90, "quantidade": 50, "exigeReceita": false, "categoriaId": 1 },
    { "id": 2, "nome": "Paracetamol", "preco": 6.50, "quantidade": 30, "exigeReceita": false, "categoriaId": 1 }
  ]
}
```

### GET /api/Categorias, listar todas

É o mesmo caminho, e volta **200** com cada categoria e os produtos dela.

### PUT /api/Categorias/1, renomear categoria

Volta **204** se der certo, **404** se a categoria não existir e **400** se o nome estiver vazio.

### PUT /api/Produtos/3, trocar o produto de categoria

Mandando outro `categoriaId` no PUT, o produto muda de categoria. Volta **204**.

### DELETE /api/Categorias/1, apagar categoria

Apaga a categoria, mas por causa do `OnDelete(SetNull)` os produtos dela continuam existindo, só que com `categoriaId: null`. Volta **204**, e **404** se a categoria não existir.

---

## 8. Como testar

No Swagger ou no `ApiFarmacia.http`, nesta ordem:

1. POST /api/Categorias com `{ "nome": "Analgésicos" }`
2. POST /api/Produtos com `"categoriaId": 1`
3. GET /api/Categorias/1: os produtos vêm dentro da categoria
4. DELETE /api/Categorias/1 e depois GET /api/Produtos/1: o produto continua, com `categoriaId: null`

Se der erro de migration pendente: apagar os dois arquivos `..._AdicionaCategoria` da pasta Migrations e rodar no Console do Gerenciador de Pacotes:

```
Add-Migration AdicionaCategoria
Update-Database
```

Observação: cadastrar produto com um `categoriaId` que não existe dá erro **500**, porque o banco recusa a chave estrangeira.
