using AskMe.Domain.Entities;

namespace AskMe.Domain.Repositories;

public interface IUserRepository : IGenericRepository<User>
{
    /// Read-only lookup by (already normalized) username.
    Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default);

    /// Read-only lookup by id.
    Task<User?> GetByIdNoTrackingAsync(Guid id, CancellationToken ct = default);

    /// Tracked lookup by (already normalized) email.
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);

    Task<User?> GetByExternalIdentityAsync(string provider, string externalId, CancellationToken ct = default);

    Task<bool> ExistsByUsernameOrEmailAsync(string username, string email, CancellationToken ct = default);
    Task<bool> UsernameExistsAsync(string username, CancellationToken ct = default);
    Task<bool> UsernameTakenByAnotherUserAsync(Guid userId, string username, CancellationToken ct = default);

    /// Substring username search - exact-prefix matches first, then alphabetical.
    Task<IReadOnlyList<User>> SearchByUsernameAsync(string query, int take, CancellationToken ct = default);

    /// Newest users first, optionally filtered by username/email substring.
    Task<IReadOnlyList<User>> GetRecentAsync(string? search, int take, CancellationToken ct = default);

    Task<int> CountAsync(CancellationToken ct = default);
}
