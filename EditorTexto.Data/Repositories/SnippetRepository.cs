using EditorTexto.Core.Entities;
using EditorTexto.Core.Enums;
using EditorTexto.Core.Interfaces.Repositories;
using EditorTexto.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace EditorTexto.Data.Repositories;

public class SnippetRepository : RepositoryBase<Snippet>, ISnippetRepository
{
    public SnippetRepository(EditorTextoDbContext context) : base(context) { }

    public async Task<IEnumerable<Snippet>> GetAtivosAsync()
        => await _dbSet
            .AsNoTracking()
            .Where(s => s.Ativo)
            .OrderBy(s => s.Tipo)
            .ThenBy(s => s.Nome)
            .ToListAsync();

    public async Task<IEnumerable<Snippet>> GetByTipoAsync(TipoSnippet tipo)
        => await _dbSet
            .AsNoTracking()
            .Where(s => s.Tipo == tipo && s.Ativo)
            .OrderBy(s => s.Nome)
            .ToListAsync();
}