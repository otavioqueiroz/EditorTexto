using EditorTexto.Core.Entities;
using EditorTexto.Core.Enums;

namespace EditorTexto.Core.Interfaces.Repositories;

public interface ISnippetRepository : IRepositoryBase<Snippet>
{
    Task<IEnumerable<Snippet>> GetAtivosAsync();
    Task<IEnumerable<Snippet>> GetByTipoAsync(TipoSnippet tipo);
}