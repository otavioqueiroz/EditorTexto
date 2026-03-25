using EditorTexto.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EditorTexto.Web.Controllers;

public class HomeController : Controller
{
    private readonly IDocumentoService _documentoService;

    public HomeController(IDocumentoService documentoService)
        => _documentoService = documentoService;

    public async Task<IActionResult> Index()
    {
        var documentos = await _documentoService.ListarAsync();
        return View(documentos);
    }

    public IActionResult Error()
        => View();
}