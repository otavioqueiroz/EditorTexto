using EditorTexto.Core.Enums;
using EditorTexto.Services.DTOs;
using EditorTexto.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EditorTexto.Web.Controllers;

/// <summary>
/// Controller MVC responsável exclusivamente por renderizar views.
/// Nenhuma lógica de negócio aqui — tudo trafega via ApiDocumentoController.
/// </summary>
public class DocumentoController : Controller
{
    private readonly IDocumentoService _documentoService;
    private readonly IModeloService _modeloService;

    public DocumentoController(
        IDocumentoService documentoService,
        IModeloService modeloService)
    {
        _documentoService = documentoService;
        _modeloService = modeloService;
    }

    // ------------------------------------------------------------------
    // GET /Documento
    // Listagem de todos os documentos com filtros opcionais via querystring
    // ------------------------------------------------------------------
    public async Task<IActionResult> Index(
        string? titulo,
        TipoAto? tipoAto,
        StatusDocumento? status)
    {
        var documentos = await _documentoService.ListarAsync();

        if (!string.IsNullOrWhiteSpace(titulo))
            documentos = documentos
                .Where(d => d.Titulo.Contains(titulo,
                    StringComparison.OrdinalIgnoreCase));

        if (tipoAto.HasValue)
            documentos = documentos.Where(d => d.TipoAto == tipoAto.Value);

        if (status.HasValue)
            documentos = documentos.Where(d => d.Status == status.Value);

        ViewBag.FiltroTitulo = titulo;
        ViewBag.FiltroTipoAto = tipoAto;
        ViewBag.FiltroStatus = status;
        ViewBag.TiposAto = Enum.GetValues<TipoAto>();
        ViewBag.StatusList = Enum.GetValues<StatusDocumento>();

        return View(documentos.ToList());
    }

    // ------------------------------------------------------------------
    // GET /Documento/Novo
    // Tela de seleção: novo a partir de modelo ou em branco
    // ------------------------------------------------------------------
    public async Task<IActionResult> Novo()
    {
        var modelos = await _modeloService.ListarAsync();
        ViewBag.Modelos = modelos.Where(m => m.Ativo).ToList();
        return View();
    }

    // ------------------------------------------------------------------
    // GET /Documento/NovoDeModelo?modeloId=1
    // Cria um rascunho novo a partir de um modelo e redireciona ao editor
    // ------------------------------------------------------------------
    public async Task<IActionResult> NovoDeModelo(int modeloId)
    {
        var modelo = await _modeloService.ObterAsync(modeloId);

        if (modelo is null)
        {
            TempData["Erro"] = $"Modelo {modeloId} não encontrado.";
            return RedirectToAction(nameof(Novo));
        }

        // Cria um rascunho inicial com o conteúdo do modelo
        var dto = new SalvarDocumentoDto
        {
            Titulo = $"Novo {modelo.TipoAtoDescricao} — {DateTime.Now:dd/MM/yyyy HH:mm}",
            TipoAto = modelo.TipoAto,
            ModeloId = modelo.Id,
            DocumentoJson = modelo.ConteudoJson,
            DocumentoHtml = modelo.ConteudoTemplate,
            Participantes = new(),
            ImoveisIds = new(),
            VeiculosIds = new()
        };

        var criado = await _documentoService.SalvarAsync(dto);
        return RedirectToAction(nameof(Editor), new { id = criado.Id });
    }

    // ------------------------------------------------------------------
    // GET /Documento/NovoEmBranco
    // Cria um rascunho vazio e redireciona ao editor
    // ------------------------------------------------------------------
    public async Task<IActionResult> NovoEmBranco()
    {
        var dto = new SalvarDocumentoDto
        {
            Titulo = $"Novo Documento — {DateTime.Now:dd/MM/yyyy HH:mm}",
            TipoAto = TipoAto.Outro,
            DocumentoJson = null,
            DocumentoHtml = null,
            Participantes = new(),
            ImoveisIds = new(),
            VeiculosIds = new()
        };

        var criado = await _documentoService.SalvarAsync(dto);
        return RedirectToAction(nameof(Editor), new { id = criado.Id });
    }

    // ------------------------------------------------------------------
    // GET /Documento/Editor/5
    // Abre o editor para um documento existente
    // ------------------------------------------------------------------
    public async Task<IActionResult> Editor(int id)
    {
        var documento = await _documentoService.ObterParaEditorAsync(id);

        if (documento is null)
        {
            TempData["Erro"] = $"Documento {id} não encontrado.";
            return RedirectToAction(nameof(Index));
        }

        if (documento.Status == StatusDocumento.Assinado ||
            documento.Status == StatusDocumento.Cancelado)
        {
            TempData["Aviso"] =
                $"Documento com status '{documento.Status}' não pode ser editado.";
            return RedirectToAction(nameof(Visualizar), new { id });
        }

        return View(documento);
    }

    // ------------------------------------------------------------------
    // GET /Documento/Visualizar/5
    // Visualização somente leitura do documento
    // ------------------------------------------------------------------
    public async Task<IActionResult> Visualizar(int id)
    {
        var documento = await _documentoService.ObterParaEditorAsync(id);

        if (documento is null)
        {
            TempData["Erro"] = $"Documento {id} não encontrado.";
            return RedirectToAction(nameof(Index));
        }

        return View(documento);
    }

    // ------------------------------------------------------------------
    // POST /Documento/Excluir/5
    // Exclusão lógica — apenas documentos em Rascunho podem ser excluídos
    // ------------------------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int id)
    {
        try
        {
            await _documentoService.ExcluirAsync(id);
            TempData["Sucesso"] = "Documento excluído com sucesso.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Erro"] = ex.Message;
        }
        catch (KeyNotFoundException)
        {
            TempData["Erro"] = $"Documento {id} não encontrado.";
        }

        return RedirectToAction(nameof(Index));
    }
}