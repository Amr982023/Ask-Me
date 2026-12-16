using AskMe.Application.Common.Exceptions;
using AskMe.Application.Common.Interfaces;
using AskMe.Application.Services.Interfaces;
using AskMe.Domain.Entities;
using AskMe.Domain.Persistence;

namespace AskMe.Application.Votes;

public class VoteService : IVoteService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRequestContextService _requestContext;

    public VoteService(IUnitOfWork unitOfWork, IRequestContextService requestContext)
    {
        _unitOfWork = unitOfWork;
        _requestContext = requestContext;
    }

    /// Casts an upvote. The application does an existence pre-check purely to
    /// return a friendlier error quickly, but the UNIQUE(QuestionId, IpAddress)
    /// database constraint (see QuestionVoteConfiguration) is the actual,
    /// final protection against duplicates under concurrent requests - a
    /// unique-violation is recognized by Infrastructure and translated below.
    public async Task<int> VoteAsync(Guid questionId, CancellationToken ct = default)
    {
        var ip = _requestContext.IpAddress;

        var question = await _unitOfWork.Questions.FindPublicAsync(questionId, ct)
            ?? throw new NotFoundException("Question", questionId);

        var alreadyVoted = await _unitOfWork.QuestionVotes.ExistsAsync(questionId, ip, ct);
        if (alreadyVoted)
            throw new DuplicateVoteException();

        _unitOfWork.QuestionVotes.Add(new QuestionVote { QuestionId = questionId, IpAddress = ip });
        question.VoteCount += 1;

        if (!await _unitOfWork.TryCommitVoteAsync(ct))
            throw new DuplicateVoteException();

        return question.VoteCount;
    }

    /// Removes the current IP's upvote from a question, if one exists.
    /// Idempotent - unvoting when there's no existing vote is a no-op rather
    /// than an error, since the frontend may retry/race a click.
    public async Task<int> UnvoteAsync(Guid questionId, CancellationToken ct = default)
    {
        var ip = _requestContext.IpAddress;

        var question = await _unitOfWork.Questions.FindPublicAsync(questionId, ct)
            ?? throw new NotFoundException("Question", questionId);

        var vote = await _unitOfWork.QuestionVotes.FindAsync(questionId, ip, ct);
        if (vote is null)
            return question.VoteCount;

        _unitOfWork.QuestionVotes.Remove(vote);
        question.VoteCount = Math.Max(0, question.VoteCount - 1);
        await _unitOfWork.CommitAsync(ct);

        return question.VoteCount;
    }
}
