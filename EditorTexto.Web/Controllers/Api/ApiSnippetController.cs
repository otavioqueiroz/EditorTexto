using EditorTexto.Core.Enums;
using EditorTexto.Services.DTOs;
using EditorTexto.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EditorTexto.Web.Controllers.Api;

[ApiController]
[Route("api/snippets")]
public class ApiSnippetController : ControllerBase
{
    private readonly ISnippetService _service;

    public ApiSnippetController(ISnippetService service)
        => _service = service;

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] TipoSnippet? tipo = null)
        => Ok(await _service.ListarAsync(tipo));

    [HttpGet("por-modelo/{modeloId:int}")]
    public async Task<IActionResult> ListarPorModelo(int modeloId)
        => Ok(await _service.ListarPorModeloAsync(modeloId));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obter(int id)
    {
        var result = await _service.ObterAsync(id);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Salvar([FromBody] SalvarSnippetDto dto)
    {
        try
        {
            var result = await _service.SalvarAsync(dto);
            return Ok(result);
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

    [HttpPost("instanciar")]
    public async Task<IActionResult> Instanciar([FromBody] InstanciarSnippetDto dto)
    {
        var result = await _service.InstanciarAsync(dto);
        return result.Sucesso ? Ok(result) : BadRequest(result);
    }
}