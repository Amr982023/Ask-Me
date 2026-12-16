using AskMe.Domain.Common;

namespace AskMe.Domain.Persistence;

public interface IRepository<TEntity> where TEntity : BaseEntity
{
    Task<TEntity?> GetByIdAsync(Guid id, CancellationToken ct);
    void Add(TEntity entity);
    void Remove(TEntity entity);
}
