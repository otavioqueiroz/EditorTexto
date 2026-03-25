namespace EditorTexto.Core.Interfaces.Services;

public interface IPdfService
{
    Task<byte[]> GerarAsync(string html, string titulo, string? cabecalho = null);
}