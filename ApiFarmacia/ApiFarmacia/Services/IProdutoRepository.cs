using ApiFarmacia.Models;

namespace ApiFarmacia.Services;

public interface IProdutoRepository
{
    Task<List<Produto>> ListarAsync();
    Task<Produto?> ObterAsync(int id);
    Task<bool> ExisteAsync(string nome, int? idIgnorado);

    void Adicionar(Produto produto);
    void Remover(Produto produto);

    Task SalvarAsync();
}