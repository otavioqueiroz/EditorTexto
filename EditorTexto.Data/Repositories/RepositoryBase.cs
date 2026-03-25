using EditorTexto.Core.Entities;
using EditorTexto.Core.Interfaces.Repositories;
using EditorTexto.Data.Context;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace EditorTexto.Data.Repositories;

/// <summary>
/// Implementação genérica do repositório base.
/// Todos os repositórios especializados herdam desta classe
/// e recebem as operações CRUD sem repetição de código.
/// </summary>
public abstract class RepositoryBase<T> : IRepositoryBase<T> where T : BaseEntity
{
    protected readonly EditorTextoDbContext _context;
    protected readonly DbSet<T> _dbSet;

    protected RepositoryBase(EditorTextoDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public virtual async Task<T?> GetByIdAsync(int id)
        => await _dbSet.FindAsync(id);

    public virtual async Task<IEnumerable<T>> GetAllAsync()
        => await _dbSet.AsNoTracking().ToListAsync();

    public virtual async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        => await _dbSet.AsNoTracking().Where(predicate).ToListAsync();

    public virtual async Task<T> AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public virtual async Task UpdateAsync(T entity)
    {
        _dbSet.Update(entity);
        await _context.SaveChangesAsync();
    }

    public virtual async Task DeleteAsync(T entity)
    {
        _dbSet.Remove(entity);
        await _context.SaveChangesAsync();
    }

    public virtual async Task<bool> ExistsAsync(int id)
        => await _dbSet.AnyAsync(e => e.Id == id);
}