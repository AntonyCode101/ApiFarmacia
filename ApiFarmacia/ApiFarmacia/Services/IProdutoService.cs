using ApiFarmacia.Models;

namespace ApiFarmacia.Services;

public interface IProdutoService
{
    Task<List<Produto>> ListarAsync();
    Task<Produto?> ObterAsync(int id);
    Task<Produto> CriarAsync(Produto produto);
    Task<bool> AtualizarAsync(int id, Produto produtoAtualizado);
    Task<bool> RemoverAsync(int id);
}