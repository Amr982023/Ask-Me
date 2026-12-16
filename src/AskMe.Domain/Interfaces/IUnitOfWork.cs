using AskMe.Domain.Interfaces.Repositories;
using AskMe.Domain.Entities;

namespace AskMe.Domain.Interfaces;

public interface IUnitOfWork
{
    IUserRepository Users { get; }
    IQuestionRepository Questions { get; }
    IAnswerRepository Answers { get; }
    IQuestionVoteRepository QuestionVotes { get; }
    IQuestionSecurityMetadataRepository QuestionSecurityMetadata { get; }
    IGenericRepository<SecurityAuditLog> SecurityAuditLogs { get; }
    IOtpCodeRepository OtpCodes { get; }
    IPendingRegistrationRepository PendingRegistrations { get; }
    IBlockedIpRepository BlockedIps { get; }
    IGenericRepository<QuestionFollowUp> QuestionFollowUps { get; }

    Task CommitAsync(CancellationToken ct);

    // Commits a new vote and the question's counter together. Returns false
    // for the duplicate constraint failure recognized by the persistence implementation.
    Task<bool> TryCommitVoteAsync(CancellationToken ct);
}
