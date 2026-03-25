using EditorTexto.Core.Entities;
using EditorTexto.Core.Interfaces.Repositories;
using EditorTexto.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace EditorTexto.Data.Repositories;

public class VeiculoRepository : RepositoryBase<Veiculo>, IVeiculoRepository
{
    public VeiculoRepository(EditorTextoDbContext context) : base(context) { }

    public async Task<IEnumerable<Veiculo>> BuscarAsync(string termo)
        => await _dbSet
            .AsNoTracking()
            .Where(v =>
                v.Marca.Contains(termo) ||
                v.Modelo.Contains(termo) ||
                v.Placa!.Contains(termo) ||
                v.Chassi!.Contains(termo) ||
                v.Renavam!.Contains(termo))
            .OrderBy(v => v.Marca)
            .ThenBy(v => v.Modelo)
            .ToListAsync();
}