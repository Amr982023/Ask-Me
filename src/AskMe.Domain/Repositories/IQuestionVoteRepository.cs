using AskMe.Domain.Entities;

namespace AskMe.Domain.Repositories;

public interface IQuestionVoteRepository : IGenericRepository<QuestionVote>
{
    Task<bool> ExistsAsync(Guid questionId, string ipAddress, CancellationToken ct = default);

    /// Tracked, so it can be removed.
    Task<QuestionVote?> GetAsync(Guid questionId, string ipAddress, CancellationToken ct = default);
}
