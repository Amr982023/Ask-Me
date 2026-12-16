using AskMe.Domain.Entities;
using AskMe.Domain.Enums;

namespace AskMe.Domain.Persistence;

public interface IUserRepository : IRepository<User>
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

public interface IQuestionRepository : IRepository<Question>
{
    Task<RepositoryPage<QuestionReadModel>> ReadPublicFeedAsync(Guid targetId, int page, int pageSize,
        string? viewerIp, bool recentFirst, string? search, CancellationToken ct);
    Task<QuestionReadModel?> ReadPublicDetailAsync(Guid id, string? viewerIp, CancellationToken ct);
    Task<RepositoryPage<QuestionReadModel>> ReadOwnerFeedAsync(Guid ownerId, int page, int pageSize,
        bool recentFirst, CancellationToken ct);
    Task<Question?> FindPublicAsync(Guid id, CancellationToken ct);
    Task<Question?> FindWithAnswerAsync(Guid id, CancellationToken ct);
    Task<bool> IsPublicAsync(Guid id, CancellationToken ct);
    Task<RepositoryPage<AdminQuestionReadModel>> ReadAdminPageAsync(int page, int pageSize, CancellationToken ct);
    Task<IReadOnlyDictionary<Guid, int>> CountByTargetUserAsync(List<Guid> userIds, CancellationToken ct);
    Task<int> CountNotDeletedAsync(CancellationToken ct);
    Task<int> CountHiddenNotDeletedAsync(CancellationToken ct);
    Task<int> CountRecentNotDeletedAsync(DateTime since, CancellationToken ct);
    Task<(int Questions, int Answers, int Votes)> ReadProfileCountsAsync(Guid userId, CancellationToken ct);
}

public interface IAnswerRepository : IRepository<Answer>
{
    Task<bool> IsOwnedByAsync(Guid id, Guid ownerId, CancellationToken ct);
    Task<IReadOnlyList<OwnedAnswerReadModel>> ReadOwnedSummariesAsync(Guid ownerId, string? search, CancellationToken ct);
    Task<int> CountAsync(CancellationToken ct);
}

public interface IQuestionVoteRepository : IRepository<QuestionVote>
{
    Task<bool> ExistsAsync(Guid questionId, string ip, CancellationToken ct);
    Task<QuestionVote?> FindAsync(Guid questionId, string ip, CancellationToken ct);
}

public interface IQuestionSecurityMetadataRepository : IRepository<QuestionSecurityMetadata>
{
    Task<QuestionSecurityMetadata?> ReadByQuestionIdAsync(Guid questionId, CancellationToken ct);
}

public interface IOtpCodeRepository : IRepository<OtpCode>
{
    Task<OtpCode?> FindMostRecentAsync(Guid userId, OtpPurpose purpose, CancellationToken ct);
    Task<IReadOnlyList<OtpCode>> FindActiveCandidatesAsync(Guid userId, OtpPurpose purpose, CancellationToken ct);
}

public interface IPendingRegistrationRepository : IRepository<PendingRegistration>
{
    Task<PendingRegistration?> FindByEmailAsync(string email, CancellationToken ct);
}

public interface IBlockedIpRepository : IRepository<BlockedIp>
{
    Task<bool> ExistsAsync(string ip, CancellationToken ct);
    Task<IReadOnlyList<BlockedIp>> ReadAllNewestFirstAsync(CancellationToken ct);
}
