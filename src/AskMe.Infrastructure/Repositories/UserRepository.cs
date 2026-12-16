using AskMe.Infrastructure.Persistence;
using AskMe.Domain.Entities;
using AskMe.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AskMe.Infrastructure.Repositories;

internal sealed class UserRepository(ApplicationDbContext db) : GenericRepository<User>(db), IUserRepository
{
    public Task<User?> FindByUsernameAsync(string username, CancellationToken ct) =>
        Entities.FirstOrDefaultAsync(u => u.Username == username, ct);

    public Task<User?> ReadByUsernameAsync(string username, CancellationToken ct) =>
        Entities.AsNoTracking().FirstOrDefaultAsync(u => u.Username == username, ct);

    public Task<User?> ReadByIdAsync(Guid id, CancellationToken ct) =>
        Entities.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id, ct);

    public Task<User?> FindByEmailAsync(string email, CancellationToken ct) =>
        Entities.FirstOrDefaultAsync(u => u.Email == email, ct);

    public Task<User?> FindByExternalIdAsync(string provider, string externalId, CancellationToken ct) =>
        Entities.FirstOrDefaultAsync(u => u.ExternalProvider == provider && u.ExternalId == externalId, ct);

    public Task<bool> HasUsernameOrEmailAsync(string username, string email, CancellationToken ct) =>
        Entities.AnyAsync(u => u.Username == username || u.Email == email, ct);

    public Task<bool> HasUsernameAsync(string username, CancellationToken ct) =>
        Entities.AnyAsync(u => u.Username == username, ct);

    public Task<bool> HasOtherUserWithUsernameAsync(Guid userId, string username, CancellationToken ct) =>
        Entities.AnyAsync(u => u.Id != userId && u.Username == username, ct);

    public async Task<IReadOnlyList<User>> SearchProfilesAsync(string query, CancellationToken ct) =>
        await Entities.AsNoTracking()
            .Where(u => u.Username.Contains(query))
            .OrderBy(u => u.Username.StartsWith(query) ? 0 : 1)
            .ThenBy(u => u.Username)
            .Take(10)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<User>> ReadAdminListAsync(string? search, CancellationToken ct)
    {
        var query = Entities.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLowerInvariant();
            query = query.Where(u => u.Username.Contains(s) || u.Email.Contains(s));
        }

        return await query.OrderByDescending(u => u.CreatedAt).Take(100).ToListAsync(ct);
    }

    public Task<int> CountAsync(CancellationToken ct) => Entities.CountAsync(ct);
}
