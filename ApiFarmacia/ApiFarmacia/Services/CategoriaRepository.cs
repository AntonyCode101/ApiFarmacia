using ApiFarmacia.Data;
using ApiFarmacia.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiFarmacia.Services;

public class CategoriaRepository : ICategoriaRepository
{
    private readonly AppDbContext _contexto;

    public CategoriaRepository(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<List<Categoria>> ListarAsync()
    {
        return await _contexto.Categorias
            .Include(c => c.Produtos)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Categoria?> ObterAsync(int id)
    {
        return await _contexto.Categorias
            .Include(c => c.Produtos)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public void Adicionar(Categoria categoria)
    {
        _contexto.Categorias.Add(categoria);
    }

    public void Remover(Categoria categoria)
    {
        _contexto.Categorias.Remove(categoria);
    }

    public async Task SalvarAsync()
    {
        await _contexto.SaveChangesAsync();
    }
}