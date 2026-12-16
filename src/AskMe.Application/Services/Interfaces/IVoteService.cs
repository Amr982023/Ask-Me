namespace AskMe.Application.Services.Interfaces;

public interface IVoteService
{
    Task<int> VoteAsync(Guid questionId, CancellationToken ct = default);
    Task<int> UnvoteAsync(Guid questionId, CancellationToken ct = default);
}
