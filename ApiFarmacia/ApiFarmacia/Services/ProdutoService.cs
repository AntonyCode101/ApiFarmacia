using ApiFarmacia.Models;

namespace ApiFarmacia.Services;

public class ProdutoService : IProdutoService
{
    private readonly IProdutoRepository _repositorio;

    public ProdutoService(IProdutoRepository repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<List<Produto>> ListarAsync()
    {
        return await _repositorio.ListarAsync();
    }

    // Devolve null quando o produto não existe
    public async Task<Produto?> ObterAsync(int id)
    {
        return await _repositorio.ObterAsync(id);
    }

    public async Task<Produto> CriarAsync(Produto produto)
    {
        //await ValidarRegrasAsync(produto, idIgnorado: null);

        produto.Id = 0;
        _repositorio.Adicionar(produto);
        await _repositorio.SalvarAsync();

        return produto;
    }

    // Devolve false quando o produto não existe
    public async Task<bool> AtualizarAsync(int id, Produto produtoAtualizado)
    {
        var produto = await _repositorio.ObterAsync(id);

        if (produto is null)
        {
            return false;
        }

        //await ValidarRegrasAsync(produtoAtualizado, idIgnorado: id);

        produto.Nome = produtoAtualizado.Nome;
        produto.Preco = produtoAtualizado.Preco;
        produto.Quantidade = produtoAtualizado.Quantidade;
        produto.exigeReceita = produtoAtualizado.exigeReceita;
        produto.CategoriaId = produtoAtualizado.CategoriaId;

        await _repositorio.SalvarAsync();

        return true;
    }

    // Devolve false quando o produto não existe
    public async Task<bool> RemoverAsync(int id)
    {
        var produto = await _repositorio.ObterAsync(id);

        if (produto is null)
        {
            return false;
        }

        _repositorio.Remover(produto);
        await _repositorio.SalvarAsync();

        return true;
    }

    //private async Task ValidarRegrasAsync(Produto produto, int? idIgnorado)
    //{
      //if (await _repositorio.ExisteAsync(produto.Nome, idIgnorado))
        //{
          //  throw new RegraDeNegocioException("Já existe um produto com esse nome e preço.");
        //}
    //}
}