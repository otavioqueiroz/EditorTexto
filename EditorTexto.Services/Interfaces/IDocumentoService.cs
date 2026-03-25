using EditorTexto.Core.Enums;
using EditorTexto.Services.DTOs;

namespace EditorTexto.Services.Interfaces;

public interface IDocumentoService
{
    Task<IEnumerable<DocumentoDto>> ListarAsync();
    Task<IEnumerable<DocumentoDto>> ListarAsync(TipoAto? tipoAto, StatusDocumento? status);
    Task<IEnumerable<DocumentoDto>> BuscarAsync(string termo);
    Task<DocumentoDto?> ObterAsync(int id);
    Task<DocumentoEditorDto?> ObterParaEditorAsync(int id);
    Task<DocumentoEditorDto?> ObterParaEdicaoAsync(int id);
    Task<DocumentoDto> CriarAsync(SalvarDocumentoDto dto);
    Task<DocumentoDto> CriarAPartirDeModeloAsync(int modeloId);
    Task<DocumentoDto> SalvarAsync(SalvarDocumentoDto dto);
    Task AlterarStatusAsync(int id, StatusDocumento novoStatus);
    Task ExcluirAsync(int id);
    Task<byte[]> GerarPdfAsync(int id);
}