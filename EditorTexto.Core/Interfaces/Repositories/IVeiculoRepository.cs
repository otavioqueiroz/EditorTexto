using EditorTexto.Core.Entities;

namespace EditorTexto.Core.Interfaces.Repositories;

public interface IVeiculoRepository : IRepositoryBase<Veiculo>
{
    Task<IEnumerable<Veiculo>> BuscarAsync(string termo);
}