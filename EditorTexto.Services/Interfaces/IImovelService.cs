using EditorTexto.Services.DTOs;

namespace EditorTexto.Services.Interfaces;

public interface IImovelService
{
    Task<IEnumerable<ImovelDto>> ListarAsync();
    Task<ImovelDto?> ObterAsync(int id);
    Task<IEnumerable<ImovelDto>> BuscarAsync(string termo);
    Task<ImovelDto> SalvarAsync(SalvarImovelDto dto);
    Task ExcluirAsync(int id);
}