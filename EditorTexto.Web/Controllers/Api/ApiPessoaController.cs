using EditorTexto.Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace EditorTexto.Web.Controllers.Api;

[ApiController]
[Route("api/pessoas")]
public class ApiPessoaController : ControllerBase
{
    private readonly IPessoaExternaService _service;

    public ApiPessoaController(IPessoaExternaService service)
        => _service = service;

    [HttpGet("buscar")]
    public async Task<IActionResult> Buscar([FromQuery] string termo)
    {
        if (string.IsNullOrWhiteSpace(termo) || termo.Length < 2)
            return BadRequest(new { erro = "Informe ao menos 2 caracteres." });

        var result = await _service.BuscarAsync(termo);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Obter(string id)
    {
        var result = await _service.GetByIdAsync(id);
        return result is null ? NotFound() : Ok(result);
    }
}