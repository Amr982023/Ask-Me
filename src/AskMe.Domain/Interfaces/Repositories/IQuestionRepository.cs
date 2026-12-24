using AskMe.Domain.Entities;
using AskMe.Domain.Projections;

namespace AskMe.Domain.Interfaces.Repositories;

public interface IQuestionRepository : IGenericRepository<Question>
{
    Task<RepositoryPage<QuestionReadModel>> ReadPublicFeedAsync(Guid targetId, int page, int pageSize,
        string? viewerIp, bool recentFirst, string? search, CancellationToken ct);
    Task<QuestionDetailReadModel?> ReadPublicDetailAsync(Guid id, string? viewerIp, CancellationToken ct);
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
