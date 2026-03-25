namespace EditorTexto.Core.Interfaces.Services;

/// <summary>
/// Contrato para o motor de renderização de templates Scriban.
/// Implementado na camada Services, mantendo o Core livre de dependências.
/// </summary>
public interface ITemplateRenderService
{
    Task<string> RenderizarAsync(string template, object contexto);
    bool ValidarTemplate(string template, out string? erro);
}