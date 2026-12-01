using ApiFarmacia.Data;
using ApiFarmacia.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiFarmacia.Services;

public class ProdutoRepository : IProdutoRepository
{
    private readonly AppDbContext _contexto;

    public ProdutoRepository(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<List<Produto>> ListarAsync()
    {
        return await _contexto.Produtos.AsNoTracking().ToListAsync();
    }

    public async Task<Produto?> ObterAsync(int id)
    {
        return await _contexto.Produtos.FindAsync(id);
    }

    public async Task<bool> ExisteAsync(string nome, int? idIgnorado)
    {
        return await _contexto.Produtos.AnyAsync(p => p.Nome == nome && p.Id != idIgnorado);
    }

    public void Adicionar(Produto produto)
    {
        _contexto.Produtos.Add(produto);
    }

    public void Remover(Produto produto)
    {
        _contexto.Produtos.Remove(produto);
    }

    public async Task SalvarAsync()
    {
        await _contexto.SaveChangesAsync();
    }
}