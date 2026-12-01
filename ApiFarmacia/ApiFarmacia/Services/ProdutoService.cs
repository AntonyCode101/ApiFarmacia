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

    // Devolve null quando o jogo não existe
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

    // Devolve false quando o jogo não existe
    public async Task<bool> AtualizarAsync(int id, Produto produtoAtualizado)
    {
        var jogo = await _repositorio.ObterAsync(id);

        if (jogo is null)
        {
            return false;
        }

        //await ValidarRegrasAsync(produtoAtualizado, idIgnorado: id);

        jogo.Nome = produtoAtualizado.Nome;
        jogo.Preco = produtoAtualizado.Preco;
        jogo.Quantidade = produtoAtualizado.Quantidade;
        jogo.exigeReceita = produtoAtualizado.exigeReceita;
        jogo.CategoriaId = produtoAtualizado.CategoriaId;

        await _repositorio.SalvarAsync();

        return true;
    }

    // Devolve false quando o jogo não existe
    public async Task<bool> RemoverAsync(int id)
    {
        var jogo = await _repositorio.ObterAsync(id);

        if (jogo is null)
        {
            return false;
        }

        _repositorio.Remover(jogo);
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