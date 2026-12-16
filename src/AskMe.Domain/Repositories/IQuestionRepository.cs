using AskMe.Domain.Common;
using AskMe.Domain.Entities;
using AskMe.Domain.Enums;
using AskMe.Domain.ReadModels;

namespace AskMe.Domain.Repositories;

public interface IQuestionRepository : IGenericRepository<Question>
{
    /// Tracked, with its Answer loaded.
    Task<Question?> GetByIdWithAnswerAsync(Guid id, CancellationToken ct = default);

    /// Tracked; only questions that are visible and not deleted.
    Task<Question?> GetVisibleByIdAsync(Guid id, CancellationToken ct = default);

    Task<bool> VisibleExistsAsync(Guid id, CancellationToken ct = default);

    Task<PagedList<QuestionReadModel>> GetPublicFeedAsync(
        Guid targetUserId, int page, int pageSize, string? viewerIp,
        QuestionSortOrder sort, string? search, CancellationToken ct = default);

    /// Everything sent to the owner that isn't deleted (hidden ones included).
    Task<PagedList<QuestionReadModel>> GetOwnerQuestionsAsync(
        Guid ownerId, int page, int pageSize, QuestionSortOrder sort, CancellationToken ct = default);

    Task<QuestionReadModel?> GetVisibleDetailAsync(Guid id, string? viewerIp, CancellationToken ct = default);

    Task<PagedList<AdminQuestionReadModel>> GetAdminPageAsync(int page, int pageSize, CancellationToken ct = default);

    Task<UserProfileStatsReadModel> GetVisibleStatsByTargetUserAsync(Guid targetUserId, CancellationToken ct = default);

    Task<Dictionary<Guid, int>> CountActiveByTargetUsersAsync(IReadOnlyCollection<Guid> userIds, CancellationToken ct = default);

    Task<int> CountActiveAsync(CancellationToken ct = default);
    Task<int> CountHiddenAsync(CancellationToken ct = default);
    Task<int> CountActiveCreatedSinceAsync(DateTime sinceUtc, CancellationToken ct = default);
}
