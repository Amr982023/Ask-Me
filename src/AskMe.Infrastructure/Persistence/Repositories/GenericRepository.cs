using AskMe.Domain.Common;
using AskMe.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AskMe.Infrastructure.Persistence.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
{
    protected readonly ApplicationDbContext Db;

    public GenericRepository(ApplicationDbContext db) => Db = db;

    protected DbSet<T> Entities => Db.Set<T>();

    public virtual Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => Entities.FirstOrDefaultAsync(e => e.Id == id, ct);

    public virtual void Add(T entity) => Entities.Add(entity);

    public virtual void Remove(T entity) => Entities.Remove(entity);
}
