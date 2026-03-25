using EditorTexto.Core.Enums;
using EditorTexto.Services.DTOs;

namespace EditorTexto.Services.Interfaces;

public interface IModeloService
{
    Task<IEnumerable<ModeloDto>> ListarAsync(TipoAto? tipoAto = null);
    Task<ModeloDto?> ObterAsync(int id);
    Task<ModeloDto> SalvarAsync(SalvarModeloDto dto);
    Task ExcluirAsync(int id);
    Task<ModeloDto> DuplicarAsync(int id);
}