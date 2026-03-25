using EditorTexto.Core.Entities;
using EditorTexto.Core.Enums;

namespace EditorTexto.Core.Interfaces.Repositories;

public interface IDocumentoRepository : IRepositoryBase<Documento>
{
    Task<Documento?> GetCompletoAsync(int id);
    Task<IEnumerable<Documento>> GetByStatusAsync(StatusDocumento status);
    Task<IEnumerable<Documento>> GetByTipoAtoAsync(TipoAto tipoAto);
    Task<IEnumerable<Documento>> BuscarAsync(string termo);
}