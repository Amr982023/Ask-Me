using AskMe.Domain.Entities;

namespace AskMe.Domain.Interfaces.Repositories;

public interface IQuestionVoteRepository : IGenericRepository<QuestionVote>
{
    Task<bool> ExistsAsync(Guid questionId, string ip, CancellationToken ct);
    Task<QuestionVote?> FindAsync(Guid questionId, string ip, CancellationToken ct);
}
