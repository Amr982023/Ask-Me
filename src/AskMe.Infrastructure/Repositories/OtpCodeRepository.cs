using AskMe.Domain.Enums;
using AskMe.Domain.Entities;
using AskMe.Domain.Interfaces.Repositories;
using AskMe.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AskMe.Infrastructure.Repositories;

internal sealed class OtpCodeRepository(ApplicationDbContext db) : GenericRepository<OtpCode>(db), IOtpCodeRepository
{
    public Task<OtpCode?> FindMostRecentAsync(Guid userId, OtpPurpose purpose, CancellationToken ct) =>
        Entities.Where(o => o.UserId == userId && o.Purpose == purpose)
            .OrderByDescending(o => o.CreatedAt)
            .FirstOrDefaultAsync(ct);

    public async Task<IReadOnlyList<OtpCode>> FindActiveCandidatesAsync(Guid userId, OtpPurpose purpose, CancellationToken ct) =>
        await Entities.Where(o => o.UserId == userId && o.Purpose == purpose && o.ConsumedAt == null && o.ExpiresAt > DateTime.UtcNow)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(ct);
}
