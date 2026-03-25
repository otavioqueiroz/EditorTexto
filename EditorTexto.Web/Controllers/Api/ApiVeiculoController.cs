using EditorTexto.Services.DTOs;
using EditorTexto.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EditorTexto.Web.Controllers.Api;

[ApiController]
[Route("api/veiculos")]
public class ApiVeiculoController : ControllerBase
{
    private readonly IVeiculoService _service;

    public ApiVeiculoController(IVeiculoService service)
        => _service = service;

    [HttpGet]
    public async Task<IActionResult> Listar()
        => Ok(await _service.ListarAsync());

    [HttpGet("buscar")]
    public async Task<IActionResult> Buscar([FromQuery] string termo)
        => Ok(await _service.BuscarAsync(termo));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obter(int id)
    {
        var result = await _service.ObterAsync(id);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Salvar([FromBody] SalvarVeiculoDto dto)
    {
        var result = await _service.SalvarAsync(dto);
        return Ok(result);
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
}