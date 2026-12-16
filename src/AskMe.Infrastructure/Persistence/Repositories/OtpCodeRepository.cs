using AskMe.Domain.Entities;
using AskMe.Domain.Enums;
using AskMe.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AskMe.Infrastructure.Persistence.Repositories;

public class OtpCodeRepository : GenericRepository<OtpCode>, IOtpCodeRepository
{
    public OtpCodeRepository(ApplicationDbContext db) : base(db) { }

    public Task<OtpCode?> GetLatestAsync(Guid userId, OtpPurpose purpose, CancellationToken ct = default)
        => Db.OtpCodes
            .Where(o => o.UserId == userId && o.Purpose == purpose)
            .OrderByDescending(o => o.CreatedAt)
            .FirstOrDefaultAsync(ct);

    public async Task<IReadOnlyList<OtpCode>> GetActiveAsync(Guid userId, OtpPurpose purpose, DateTime nowUtc, CancellationToken ct = default)
    {
        return await Db.OtpCodes
            .Where(o => o.UserId == userId && o.Purpose == purpose && o.ConsumedAt == null && o.ExpiresAt > nowUtc)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(ct);
    }
}
