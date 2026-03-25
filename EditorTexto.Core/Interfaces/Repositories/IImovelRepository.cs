using EditorTexto.Core.Entities;

namespace EditorTexto.Core.Interfaces.Repositories;

public interface IImovelRepository : IRepositoryBase<Imovel>
{
    Task<IEnumerable<Imovel>> BuscarAsync(string termo);
}