using AskMe.Domain.Entities;

namespace AskMe.Domain.Interfaces.Repositories;

public interface IUserRepository : IGenericRepository<User>
{
    Task<User?> FindByUsernameAsync(string username, CancellationToken ct);
    Task<User?> ReadByUsernameAsync(string username, CancellationToken ct);
    Task<User?> ReadByIdAsync(Guid id, CancellationToken ct);
    Task<User?> FindByEmailAsync(string email, CancellationToken ct);
    Task<User?> FindByExternalIdAsync(string provider, string externalId, CancellationToken ct);
    Task<bool> HasUsernameOrEmailAsync(string username, string email, CancellationToken ct);
    Task<bool> HasUsernameAsync(string username, CancellationToken ct);
    Task<bool> HasOtherUserWithUsernameAsync(Guid userId, string username, CancellationToken ct);
    Task<IReadOnlyList<User>> SearchProfilesAsync(string query, CancellationToken ct);
    Task<IReadOnlyList<User>> ReadAdminListAsync(string? search, CancellationToken ct);
    Task<int> CountAsync(CancellationToken ct);
}
