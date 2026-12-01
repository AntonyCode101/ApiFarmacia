using ApiFarmacia.Models;

namespace ApiFarmacia.Services;

public class CategoriaService : ICategoriaService
{
    private readonly ICategoriaRepository _repositorio;

    public CategoriaService(ICategoriaRepository repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<List<Categoria>> ListarAsync()
    {
        return await _repositorio.ListarAsync();
    }

    public async Task<Categoria?> ObterAsync(int id)
    {
        return await _repositorio.ObterAsync(id);
    }

    public async Task<Categoria> CriarAsync(Categoria categoria)
    {
        if (string.IsNullOrWhiteSpace(categoria.Nome))
        {
            throw new RegraDeNegocioException("O nome da categoria é obrigatório.");
        }

        categoria.Id = 0;
        categoria.Produtos = new List<Produto>();
        _repositorio.Adicionar(categoria);
        await _repositorio.SalvarAsync();

        return categoria;
    }

    public async Task<bool> AtualizarAsync(int id, Categoria categoriaAtualizada)
    {
        var categoria = await _repositorio.ObterAsync(id);

        if (categoria is null)
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(categoriaAtualizada.Nome))
        {
            throw new RegraDeNegocioException("O nome da categoria é obrigatório.");
        }

        categoria.Nome = categoriaAtualizada.Nome;

        await _repositorio.SalvarAsync();

        return true;
    }

    public async Task<bool> RemoverAsync(int id)
    {
        var categoria = await _repositorio.ObterAsync(id);

        if (categoria is null)
        {
            return false;
        }

        _repositorio.Remover(categoria);
        await _repositorio.SalvarAsync();

        return true;
    }
}