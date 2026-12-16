namespace AskMe.Application.Interfaces.Services;

public interface IVoteService
{
    Task<int> VoteAsync(Guid questionId, CancellationToken ct = default);
    Task<int> UnvoteAsync(Guid questionId, CancellationToken ct = default);
}
