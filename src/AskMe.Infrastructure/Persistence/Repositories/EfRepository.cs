using AskMe.Domain.Common;
using AskMe.Domain.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AskMe.Infrastructure.Persistence.Repositories;

internal class EfRepository<TEntity>(ApplicationDbContext db) : IRepository<TEntity> where TEntity : BaseEntity
{
    protected DbSet<TEntity> Entities { get; } = db.Set<TEntity>();

    // Tracked, like the original service queries. Edits are committed by the Unit of Work.
    public Task<TEntity?> GetByIdAsync(Guid id, CancellationToken ct) =>
        Entities.FirstOrDefaultAsync(entity => entity.Id == id, ct);

    public void Add(TEntity entity) => Entities.Add(entity);
    public void Remove(TEntity entity) => Entities.Remove(entity);
}
