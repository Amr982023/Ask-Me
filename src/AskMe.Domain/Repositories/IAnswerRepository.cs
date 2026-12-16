using AskMe.Domain.Entities;
using AskMe.Domain.ReadModels;

namespace AskMe.Domain.Repositories;

public interface IAnswerRepository : IGenericRepository<Answer>
{
    /// True when the answer exists and belongs to a question sent to ownerId.
    Task<bool> IsOwnedByTargetUserAsync(Guid answerId, Guid ownerId, CancellationToken ct = default);

    Task<IReadOnlyList<AnswerSummaryReadModel>> GetRecentSummariesAsync(
        Guid ownerId, string? search, int take, CancellationToken ct = default);

    Task<int> CountAsync(CancellationToken ct = default);
}
