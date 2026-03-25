using EditorTexto.Core.Entities;
using EditorTexto.Core.Interfaces.Repositories;
using EditorTexto.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace EditorTexto.Data.Repositories;

public class PessoaDemoRepository : RepositoryBase<PessoaDemo>, IPessoaDemoRepository
{
    public PessoaDemoRepository(EditorTextoDbContext context) : base(context) { }

    public async Task<IEnumerable<PessoaDemo>> BuscarAsync(string termo)
        => await _dbSet
            .AsNoTracking()
            .Where(p =>
                p.NomeCompleto.Contains(termo) ||
                p.Cpf!.Contains(termo))
            .OrderBy(p => p.NomeCompleto)
            .ToListAsync();

    public async Task<PessoaDemo?> GetByCpfAsync(string cpf)
        => await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Cpf == cpf);
}