using EditorTexto.Services.DTOs;

namespace EditorTexto.Services.Interfaces;

public interface IVeiculoService
{
    Task<IEnumerable<VeiculoDto>> ListarAsync();
    Task<VeiculoDto?> ObterAsync(int id);
    Task<IEnumerable<VeiculoDto>> BuscarAsync(string termo);
    Task<VeiculoDto> SalvarAsync(SalvarVeiculoDto dto);
    Task ExcluirAsync(int id);
}