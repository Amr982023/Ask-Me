using AskMe.Domain.Common;

namespace AskMe.Domain.Repositories;

// Common CRUD operations shared by every repository. Changes are only
// persisted when IUnitOfWork.SaveChangesAsync is called.
public interface IGenericRepository<T> where T : BaseEntity
{
    /// Tracked lookup by primary key - use when the entity will be modified.
    Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default);
    void Add(T entity);
    void Remove(T entity);
}
