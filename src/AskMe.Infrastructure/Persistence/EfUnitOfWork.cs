using AskMe.Domain.Entities;
using AskMe.Domain.Persistence;
using AskMe.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AskMe.Infrastructure.Persistence;

internal sealed class EfUnitOfWork(ApplicationDbContext db) : IUnitOfWork
{
    public IUserRepository Users { get; } = new UserRepository(db);
    public IQuestionRepository Questions { get; } = new QuestionRepository(db);
    public IAnswerRepository Answers { get; } = new AnswerRepository(db);
    public IQuestionVoteRepository QuestionVotes { get; } = new QuestionVoteRepository(db);
    public IQuestionSecurityMetadataRepository QuestionSecurityMetadata { get; } = new QuestionSecurityMetadataRepository(db);
    public IRepository<SecurityAuditLog> SecurityAuditLogs { get; } = new EfRepository<SecurityAuditLog>(db);
    public IOtpCodeRepository OtpCodes { get; } = new OtpCodeRepository(db);
    public IPendingRegistrationRepository PendingRegistrations { get; } = new PendingRegistrationRepository(db);
    public IBlockedIpRepository BlockedIps { get; } = new BlockedIpRepository(db);
    public IRepository<QuestionFollowUp> QuestionFollowUps { get; } = new EfRepository<QuestionFollowUp>(db);

    public async Task CommitAsync(CancellationToken ct) => await db.SaveChangesAsync(ct);

    public async Task<bool> TryCommitVoteAsync(CancellationToken ct)
    {
        try
        {
            await CommitAsync(ct);
            return true;
        }
        catch (DbUpdateException ex) when (IsUniqueConstraintViolation(ex))
        {
            return false;
        }
    }

    private static bool IsUniqueConstraintViolation(DbUpdateException ex)
    {
        // Preserve the previous PostgreSQL duplicate-vote matching behavior.
        var message = ex.InnerException?.Message ?? ex.Message;
        return message.Contains("23505") || message.Contains("duplicate key", StringComparison.OrdinalIgnoreCase);
    }
}
