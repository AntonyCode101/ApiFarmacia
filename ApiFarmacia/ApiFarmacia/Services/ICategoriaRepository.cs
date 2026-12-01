using ApiFarmacia.Models;

namespace ApiFarmacia.Services;

public interface ICategoriaRepository
{
    Task<List<Categoria>> ListarAsync();
    Task<Categoria?> ObterAsync(int id);

    void Adicionar(Categoria categoria);
    void Remover(Categoria categoria);

    Task SalvarAsync();
}