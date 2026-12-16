using AskMe.Domain.Entities;
using AskMe.Domain.Enums;

namespace AskMe.Domain.Interfaces.Repositories;

public interface IOtpCodeRepository : IGenericRepository<OtpCode>
{
    Task<OtpCode?> FindMostRecentAsync(Guid userId, OtpPurpose purpose, CancellationToken ct);
    Task<IReadOnlyList<OtpCode>> FindActiveCandidatesAsync(Guid userId, OtpPurpose purpose, CancellationToken ct);
}
