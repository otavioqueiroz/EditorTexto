using EditorTexto.Core.Entities;
using EditorTexto.Core.Enums;
using EditorTexto.Core.Interfaces.Repositories;
using EditorTexto.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace EditorTexto.Data.Repositories;

public class ModeloRepository : RepositoryBase<Modelo>, IModeloRepository
{
    public ModeloRepository(EditorTextoDbContext context) : base(context) { }

    public async Task<Modelo?> GetComSnippetsAsync(int id)
    => await _context.Modelos
        .Include(m => m.ModeloSnippets)
            .ThenInclude(ms => ms.Snippet)
        .Include(m => m.Snippets)
        .FirstOrDefaultAsync(m => m.Id == id);

    public async Task<IEnumerable<Modelo>> GetAtivosAsync()
        => await _context.Modelos
            .Where(m => m.Ativo)
            .OrderBy(m => m.Nome)
            .ToListAsync();

    public async Task<IEnumerable<Modelo>> GetByTipoAtoAsync(TipoAto tipoAto)
        => await _context.Modelos
            .Where(m => m.TipoAto == tipoAto && m.Ativo)
            .OrderBy(m => m.Nome)
            .ToListAsync();

    public async Task<IEnumerable<Modelo>> BuscarAsync(string termo)
        => await _context.Modelos
            .Where(m => m.Nome.Contains(termo) ||
                        (m.Descricao != null && m.Descricao.Contains(termo)))
            .OrderBy(m => m.Nome)
            .ToListAsync();
}