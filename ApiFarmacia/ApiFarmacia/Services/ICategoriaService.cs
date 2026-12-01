using ApiFarmacia.Models;

namespace ApiFarmacia.Services;

public interface ICategoriaService
{
    Task<List<Categoria>> ListarAsync();
    Task<Categoria?> ObterAsync(int id);
    Task<Categoria> CriarAsync(Categoria categoria);
    Task<bool> AtualizarAsync(int id, Categoria categoriaAtualizada);
    Task<bool> RemoverAsync(int id);
}