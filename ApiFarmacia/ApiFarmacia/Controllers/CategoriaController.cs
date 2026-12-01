using ApiFarmacia.Models;
using ApiFarmacia.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiFarmacia.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaService _servico;

    public CategoriasController(ICategoriaService servico)
    {
        _servico = servico;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Categoria>>> GetCategorias()
    {
        return Ok(await _servico.ListarAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Categoria>> GetCategoria(int id)
    {
        var categoria = await _servico.ObterAsync(id);

        if (categoria is null)
        {
            return NotFound();
        }

        return Ok(categoria);
    }

    [HttpPost]
    public async Task<ActionResult<Categoria>> PostCategoria(Categoria categoria)
    {
        try
        {
            var criada = await _servico.CriarAsync(categoria);
            return CreatedAtAction(nameof(GetCategoria), new { id = criada.Id }, criada);
        }
        catch (RegraDeNegocioException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutCategoria(int id, Categoria categoriaAtualizada)
    {
        try
        {
            var atualizada = await _servico.AtualizarAsync(id, categoriaAtualizada);

            if (!atualizada)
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
    public async Task<IActionResult> DeleteCategoria(int id)
    {
        var removida = await _servico.RemoverAsync(id);

        if (!removida)
        {
            return NotFound();
        }

        return NoContent();
    }
}