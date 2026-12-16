using AskMe.Domain.Entities;
using AskMe.Domain.Exceptions;
using AskMe.Domain.Repositories;
using AskMe.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace AskMe.Infrastructure.Persistence;

// Wraps the request-scoped ApplicationDbContext. Every repository it exposes
// shares that one context, so a single SaveChangesAsync commits all of the
// changes made through any of them.
public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _db;

    private IUserRepository? _users;
    private IQuestionRepository? _questions;
    private IAnswerRepository? _answers;
    private IQuestionVoteRepository? _questionVotes;
    private IQuestionSecurityMetadataRepository? _securityMetadata;
    private IOtpCodeRepository? _otpCodes;
    private IPendingRegistrationRepository? _pendingRegistrations;
    private IBlockedIpRepository? _blockedIps;
    private IGenericRepository<QuestionFollowUp>? _followUps;
    private IGenericRepository<SecurityAuditLog>? _auditLogs;

    public UnitOfWork(ApplicationDbContext db) => _db = db;

    public IUserRepository Users => _users ??= new UserRepository(_db);
    public IQuestionRepository Questions => _questions ??= new QuestionRepository(_db);
    public IAnswerRepository Answers => _answers ??= new AnswerRepository(_db);
    public IQuestionVoteRepository QuestionVotes => _questionVotes ??= new QuestionVoteRepository(_db);
    public IQuestionSecurityMetadataRepository SecurityMetadata => _securityMetadata ??= new QuestionSecurityMetadataRepository(_db);
    public IOtpCodeRepository OtpCodes => _otpCodes ??= new OtpCodeRepository(_db);
    public IPendingRegistrationRepository PendingRegistrations => _pendingRegistrations ??= new PendingRegistrationRepository(_db);
    public IBlockedIpRepository BlockedIps => _blockedIps ??= new BlockedIpRepository(_db);
    public IGenericRepository<QuestionFollowUp> FollowUps => _followUps ??= new GenericRepository<QuestionFollowUp>(_db);
    public IGenericRepository<SecurityAuditLog> AuditLogs => _auditLogs ??= new GenericRepository<SecurityAuditLog>(_db);

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        try
        {
            return await _db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (IsUniqueConstraintViolation(ex))
        {
            throw new UniqueConstraintViolationException(ex);
        }
    }

    private static bool IsUniqueConstraintViolation(DbUpdateException ex)
    {
        // Postgres unique_violation SQLSTATE is 23505, surfaced by Npgsql on
        // the inner exception; the message check is kept as a fallback.
        if (ex.InnerException is PostgresException { SqlState: "23505" })
            return true;

        var message = ex.InnerException?.Message ?? ex.Message;
        return message.Contains("23505") || message.Contains("duplicate key", StringComparison.OrdinalIgnoreCase);
    }
}
