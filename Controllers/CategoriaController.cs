using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using TarefasAPI.Serices;

namespace TarefasAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriaController(CategoriaService categoriaService) : ControllerBase
{
    private readonly CategoriaService categoriaService = categoriaService;



    [HttpGet()]
    public async Task<ActionResult<List<Categoria>>> ListarAsync()
    {
        try
        {
            List<Categoria> retorno = await categoriaService.ListarAsync();
            return Ok(retorno);
        }
        catch (Exception ex)
        {
            return NotFound(ex.Message);
        }
    }



    [HttpPost]
    public async Task<ActionResult<Categoria>> IncluirAsync([FromBody] Categoria categoria)
    {
        try
        {
            Categoria retorno = await categoriaService.IncluirAsync(categoria);
            return Created("", retorno);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    [HttpPut("{id}")]
    public async Task<ActionResult> AlterarAsync(int id, [FromBody] Categoria categoria)
    {
        try
        {
            await categoriaService.AlterarAsync(id, categoria);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound("Categoria não encontrada");
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> ExcluirAsync(int id)
    {
        try
        {
            await categoriaService.ExcluirAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound("Categoria não encontrada");
        }
    }

}