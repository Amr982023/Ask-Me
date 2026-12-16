using AskMe.Domain.Entities;
using AskMe.Domain.Enums;

namespace AskMe.Domain.Repositories;

public interface IOtpCodeRepository : IGenericRepository<OtpCode>
{
    /// The most recently created code for this user+purpose (any state).
    Task<OtpCode?> GetLatestAsync(Guid userId, OtpPurpose purpose, CancellationToken ct = default);

    /// Unconsumed, unexpired codes for this user+purpose, newest first (tracked).
    Task<IReadOnlyList<OtpCode>> GetActiveAsync(Guid userId, OtpPurpose purpose, DateTime nowUtc, CancellationToken ct = default);
}
