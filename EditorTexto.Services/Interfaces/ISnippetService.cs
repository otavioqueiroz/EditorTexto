using EditorTexto.Services.DTOs;

namespace EditorTexto.Services.Interfaces;

public interface ISnippetService
{
    Task<IEnumerable<SnippetDto>> ListarAsync();
    Task<SnippetDto?> ObterAsync(int id);
    Task<IEnumerable<SnippetDto>> ListarPorModeloAsync(int modeloId);
    Task<SnippetDto> CriarAsync(SnippetDto dto);
    Task<SnippetDto> AtualizarAsync(SnippetDto dto);
    Task ExcluirAsync(int id);
    Task<InstanciarSnippetResultDto> InstanciarAsync(int snippetId, Dictionary<string, string> valores);
}