using EditorTexto.Core.Entities;
using System.Linq.Expressions;

namespace EditorTexto.Core.Interfaces.Repositories;

/// <summary>
/// Contrato genérico de repositório. Define as operações CRUD básicas
/// que todas as entidades compartilham. Implementado na camada Data.
/// A camada Services depende apenas desta interface, nunca do EF Core diretamente.
/// </summary>
public interface IRepositoryBase<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);
    Task<bool> ExistsAsync(int id);
}