using ApiFarmacia.Models;
using ApiFarmacia.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiFarmacia.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProdutosController : ControllerBase
{
    private readonly IProdutoService _servico;

    public ProdutosController(IProdutoService servico)
    {
        _servico = servico;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Produto>>> GetProdutos()
    {
        return Ok(await _servico.ListarAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Produto>> GetProduto(int id)
    {
        var produto = await _servico.ObterAsync(id);

        if (produto is null)
        {
            return NotFound();
        }

        return Ok(produto);
    }
    
    [HttpPost]
    public async Task<ActionResult<Produto>> PostProduto(Produto produto)
    {
        try
        {
            var criado = await _servico.CriarAsync(produto);
            return CreatedAtAction(nameof(GetProduto), new { id = criado.Id }, criado);
        }
        catch (RegraDeNegocioException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutProduto(int id, Produto produtoAtualizado)
    {
        try
        {
            var atualizado = await _servico.AtualizarAsync(id, produtoAtualizado);

            if (!atualizado)
            {
                return NotFound();
            }

            return NoContent();
        }
        catch (RegraDeNegocioException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduto(int id)
    {
        var removido = await _servico.RemoverAsync(id);

        if (!removido)
        {
            return NotFound();
        }

        return NoContent();
    }
}