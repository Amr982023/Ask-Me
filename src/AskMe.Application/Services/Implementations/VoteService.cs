using AskMe.Application.Common.Exceptions;
using AskMe.Application.Common.Interfaces;
using AskMe.Application.Services.Interfaces;
using AskMe.Domain.Entities;
using AskMe.Domain.Exceptions;
using AskMe.Domain.Repositories;

namespace AskMe.Application.Services.Implementations;

public class VoteService : IVoteService
{
    private readonly IUnitOfWork _uow;
    private readonly IRequestContextService _requestContext;

    public VoteService(IUnitOfWork uow, IRequestContextService requestContext)
    {
        _uow = uow;
        _requestContext = requestContext;
    }

    /// Casts an upvote. The application does an existence pre-check purely to
    /// return a friendlier error quickly, but the UNIQUE(QuestionId, IpAddress)
    /// database constraint (see QuestionVoteConfiguration) is the actual,
    /// final protection against duplicates under concurrent requests - the
    /// Unit of Work surfaces a violation as UniqueConstraintViolationException,
    /// which is translated below.
    public async Task<int> VoteAsync(Guid questionId, CancellationToken ct = default)
    {
        var ip = _requestContext.IpAddress;

        var question = await _uow.Questions.GetVisibleByIdAsync(questionId, ct)
            ?? throw new NotFoundException("Question", questionId);

        var alreadyVoted = await _uow.QuestionVotes.ExistsAsync(questionId, ip, ct);
        if (alreadyVoted)
            throw new DuplicateVoteException();

        _uow.QuestionVotes.Add(new QuestionVote { QuestionId = questionId, IpAddress = ip });
        question.AddVote();

        try
        {
            await _uow.SaveChangesAsync(ct);
        }
        catch (UniqueConstraintViolationException)
        {
            // A concurrent request beat us to it between the check above and
            // the insert - the DB constraint is what actually caught it.
            throw new DuplicateVoteException();
        }

        return question.VoteCount;
    }

    /// Removes the current IP's upvote from a question, if one exists.
    /// Idempotent - unvoting when there's no existing vote is a no-op rather
    /// than an error, since the frontend may retry/race a click.
    public async Task<int> UnvoteAsync(Guid questionId, CancellationToken ct = default)
    {
        var ip = _requestContext.IpAddress;

        var question = await _uow.Questions.GetVisibleByIdAsync(questionId, ct)
            ?? throw new NotFoundException("Question", questionId);

        var vote = await _uow.QuestionVotes.GetAsync(questionId, ip, ct);
        if (vote is null)
            return question.VoteCount;

        _uow.QuestionVotes.Remove(vote);
        question.RemoveVote();
        await _uow.SaveChangesAsync(ct);

        return question.VoteCount;
    }
}
