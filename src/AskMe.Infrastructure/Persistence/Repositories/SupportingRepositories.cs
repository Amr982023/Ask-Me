using AskMe.Domain.Entities;
using AskMe.Domain.Enums;
using AskMe.Domain.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AskMe.Infrastructure.Persistence.Repositories;

internal sealed class AnswerRepository(ApplicationDbContext db) : EfRepository<Answer>(db), IAnswerRepository
{
    public Task<bool> IsOwnedByAsync(Guid id, Guid ownerId, CancellationToken ct) =>
        Entities.AsNoTracking().AnyAsync(a => a.Id == id && a.Question!.TargetUserId == ownerId, ct);

    public async Task<IReadOnlyList<OwnedAnswerReadModel>> ReadOwnedSummariesAsync(Guid ownerId, string? search, CancellationToken ct)
    {
        var query = Entities.AsNoTracking().Where(a => a.Question!.TargetUserId == ownerId);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            query = query.Where(a => a.Content.Contains(s) || a.Question!.Content.Contains(s));
        }

        return await query.OrderByDescending(a => a.CreatedAt).Take(20)
            .Select(a => new OwnedAnswerReadModel(a.Id, a.QuestionId, a.Question!.Content, a.Content))
            .ToListAsync(ct);
    }

    public Task<int> CountAsync(CancellationToken ct) => Entities.CountAsync(ct);
}

internal sealed class QuestionVoteRepository(ApplicationDbContext db) : EfRepository<QuestionVote>(db), IQuestionVoteRepository
{
    public Task<bool> ExistsAsync(Guid questionId, string ip, CancellationToken ct) =>
        Entities.AnyAsync(v => v.QuestionId == questionId && v.IpAddress == ip, ct);

    public Task<QuestionVote?> FindAsync(Guid questionId, string ip, CancellationToken ct) =>
        Entities.FirstOrDefaultAsync(v => v.QuestionId == questionId && v.IpAddress == ip, ct);
}

internal sealed class QuestionSecurityMetadataRepository(ApplicationDbContext db)
    : EfRepository<QuestionSecurityMetadata>(db), IQuestionSecurityMetadataRepository
{
    public Task<QuestionSecurityMetadata?> ReadByQuestionIdAsync(Guid questionId, CancellationToken ct) =>
        Entities.AsNoTracking().FirstOrDefaultAsync(m => m.QuestionId == questionId, ct);
}

internal sealed class OtpCodeRepository(ApplicationDbContext db) : EfRepository<OtpCode>(db), IOtpCodeRepository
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

internal sealed class PendingRegistrationRepository(ApplicationDbContext db)
    : EfRepository<PendingRegistration>(db), IPendingRegistrationRepository
{
    public Task<PendingRegistration?> FindByEmailAsync(string email, CancellationToken ct) =>
        Entities.FirstOrDefaultAsync(p => p.Email == email, ct);
}

internal sealed class BlockedIpRepository(ApplicationDbContext db) : EfRepository<BlockedIp>(db), IBlockedIpRepository
{
    public Task<bool> ExistsAsync(string ip, CancellationToken ct) => Entities.AnyAsync(b => b.IpAddress == ip, ct);

    public async Task<IReadOnlyList<BlockedIp>> ReadAllNewestFirstAsync(CancellationToken ct) =>
        await Entities.AsNoTracking().OrderByDescending(b => b.CreatedAt).ToListAsync(ct);
}
