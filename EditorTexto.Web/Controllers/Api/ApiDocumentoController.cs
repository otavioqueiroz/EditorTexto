using EditorTexto.Core.Enums;
using EditorTexto.Services.DTOs;
using EditorTexto.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EditorTexto.Web.Controllers.Api;

[ApiController]
[Route("api/documentos")]
public class ApiDocumentoController : ControllerBase
{
    private readonly IDocumentoService _service;

    public ApiDocumentoController(IDocumentoService service)
        => _service = service;

    [HttpGet]
    public async Task<IActionResult> Listar(
        [FromQuery] TipoAto? tipoAto = null,
        [FromQuery] StatusDocumento? status = null)
    {
        var result = await _service.ListarAsync(tipoAto, status);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obter(int id)
    {
        var result = await _service.ObterAsync(id);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet("{id:int}/editor")]
    public async Task<IActionResult> ObterParaEdicao(int id)
    {
        var result = await _service.ObterParaEdicaoAsync(id);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet("buscar")]
    public async Task<IActionResult> Buscar([FromQuery] string termo)
    {
        var result = await _service.BuscarAsync(termo);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] SalvarDocumentoDto dto)
    {
        try
        {
            var result = await _service.CriarAsync(dto);
            return CreatedAtAction(nameof(Obter), new { id = result.Id }, result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { erro = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Salvar(int id, [FromBody] SalvarDocumentoDto dto)
    {
        try
        {
            dto.Id = id;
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

    [HttpPost("{id:int}/status")]
    public async Task<IActionResult> AlterarStatus(
        int id,
        [FromBody] AlterarStatusDto dto)
    {
        try
        {
            await _service.AlterarStatusAsync(id, dto.NovoStatus);
            return NoContent();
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

    [HttpGet("{id:int}/pdf")]
    public async Task<IActionResult> GerarPdf(int id)
    {
        try
        {
            var bytes = await _service.GerarPdfAsync(id);
            return File(bytes, "application/pdf",
                $"documento_{id}_{DateTime.Now:yyyyMMddHHmmss}.pdf");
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

    [HttpPost("a-partir-de-modelo/{modeloId:int}")]
    public async Task<IActionResult> CriarAPartirDeModelo(
        int modeloId,
        [FromBody] CriarDeModeloDto dto)
    {
        try
        {
            var result = await _service.CriarAPartirDeModeloAsync(modeloId, dto.TipoAto);
            return CreatedAtAction(nameof(Obter), new { id = result.Id }, result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { erro = ex.Message });
        }
    }
}

public record AlterarStatusDto(StatusDocumento NovoStatus);
public record CriarDeModeloDto(TipoAto TipoAto);