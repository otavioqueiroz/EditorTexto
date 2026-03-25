using EditorTexto.Core.Entities;
using EditorTexto.Core.Interfaces.Repositories;
using EditorTexto.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace EditorTexto.Data.Repositories;

public class ImovelRepository : RepositoryBase<Imovel>, IImovelRepository
{
    public ImovelRepository(EditorTextoDbContext context) : base(context) { }

    public async Task<IEnumerable<Imovel>> BuscarAsync(string termo)
        => await _dbSet
            .AsNoTracking()
            .Where(i =>
                i.Descricao.Contains(termo) ||
                i.Matricula!.Contains(termo) ||
                i.Logradouro!.Contains(termo) ||
                i.Cidade!.Contains(termo))
            .OrderBy(i => i.Descricao)
            .ToListAsync();
}