using EditorTexto.Core.Entities;
using EditorTexto.Core.Enums;

namespace EditorTexto.Core.Interfaces.Repositories;

public interface IModeloRepository : IRepositoryBase<Modelo>
{
    Task<Modelo?> GetComSnippetsAsync(int id);
    Task<IEnumerable<Modelo>> GetAtivosAsync();
    Task<IEnumerable<Modelo>> GetByTipoAtoAsync(TipoAto tipoAto);
    Task<IEnumerable<Modelo>> BuscarAsync(string termo);
}