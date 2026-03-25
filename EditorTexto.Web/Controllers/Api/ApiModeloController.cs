using EditorTexto.Core.Enums;
using EditorTexto.Services.DTOs;
using EditorTexto.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EditorTexto.Web.Controllers.Api;

[ApiController]
[Route("api/modelos")]
public class ApiModeloController : ControllerBase
{
    private readonly IModeloService _service;

    public ApiModeloController(IModeloService service)
        => _service = service;

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] TipoAto? tipoAto = null)
        => Ok(await _service.ListarAsync(tipoAto));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obter(int id)
    {
        var result = await _service.ObterAsync(id);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Salvar([FromBody] SalvarModeloDto dto)
    {
        try
        {
            var result = await _service.SalvarAsync(dto);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { erro = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        try
        {
            await _service.ExcluirAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { erro = ex.Message });
        }
    }

    [HttpPost("{id:int}/duplicar")]
    public async Task<IActionResult> Duplicar(int id)
    {
        try
        {
            var result = await _service.DuplicarAsync(id);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { erro = ex.Message });
        }
    }
}