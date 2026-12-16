using AskMe.Application.DTOs.Request;
using AskMe.Application.Exceptions;
using AskMe.Application.Services;
using AskMe.Domain.Entities;
using AskMe.Domain.Projections;
using NSubstitute;

namespace AskMe.UnitTests;

public class QuestionsAndVotesTests
{
    private readonly TestDoubles _d = new();

    [Fact]
    public async Task Non_owner_cannot_hide_a_question_and_nothing_is_committed()
    {
        var question = Question();
        _d.Questions.GetByIdAsync(question.Id, default).Returns(question);

        await Assert.ThrowsAsync<ForbiddenException>(() =>
            _d.QuestionsService().HideQuestionAsync(question.Id, Guid.NewGuid()));
        Assert.True(question.IsVisible);
        await _d.Work.DidNotReceive().CommitAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Owner_can_hide_a_question_and_commits_once()
    {
        var question = Question();
        _d.Questions.GetByIdAsync(question.Id, default).Returns(question);

        await _d.QuestionsService().HideQuestionAsync(question.Id, question.TargetUserId);
        Assert.False(question.IsVisible);
        await _d.Work.Received(1).CommitAsync(default);
    }

    [Fact]
    public async Task Anonymous_submission_keeps_identity_only_in_security_metadata_and_commits_both_once()
    {
        var target = new User { Username = "owner", Email = "owner@example.test" };
        var author = Guid.NewGuid();
        _d.Users.FindByUsernameAsync(target.Username, default).Returns(target);
        Question? question = null;
        QuestionSecurityMetadata? metadata = null;
        _d.Questions.When(r => r.Add(Arg.Any<Question>())).Do(call => question = call.Arg<Question>());
        _d.Metadata.When(r => r.Add(Arg.Any<QuestionSecurityMetadata>())).Do(call => metadata = call.Arg<QuestionSecurityMetadata>());
        _d.Work.CommitAsync(default).Returns(_ =>
        {
            Assert.NotNull(question);
            Assert.Null(question.AuthorUserId);
            Assert.True(question.IsAnonymous);
            Assert.Equal("text", question.Content);
            Assert.NotNull(metadata);
            Assert.Equal(question.Id, metadata.QuestionId);
            Assert.Equal(author, metadata.AuthenticatedUserId);
            return Task.CompletedTask;
        });

        var id = await _d.QuestionsService().SubmitQuestionAsync("OWNER", new(" text ", true), author);
        Assert.Equal(question?.Id, id);
        await _d.Work.Received(1).CommitAsync(default);
    }

    [Fact]
    public async Task Anonymous_projection_maps_to_response_without_author_fields_filled()
    {
        var id = Guid.NewGuid();
        _d.Questions.ReadPublicDetailAsync(id, null, default).Returns(new QuestionReadModel(id, "text",
            true, 0, DateTime.UtcNow, true, null, null, false, null, null, null, null, []));
        var response = await _d.QuestionsService().GetQuestionDetailAsync(id, null);
        Assert.True(response.IsAnonymous);
        Assert.Null(response.AuthorUsername);
        Assert.Null(response.AuthorDisplayName);
    }

    [Fact]
    public async Task Existing_vote_is_rejected_without_insert_or_commit()
    {
        var question = Question();
        _d.Questions.FindPublicAsync(question.Id, default).Returns(question);
        _d.Votes.ExistsAsync(question.Id, TestDoubles.Ip, default).Returns(true);

        await Assert.ThrowsAsync<DuplicateVoteException>(() => new VoteService(_d.Work, _d.Request).VoteAsync(question.Id));
        _d.Votes.DidNotReceive().Add(Arg.Any<QuestionVote>());
        await _d.Work.DidNotReceive().TryCommitVoteAsync(default);
    }

    [Fact]
    public async Task Duplicate_reported_by_commit_is_mapped_to_the_same_application_exception()
    {
        var question = Question();
        _d.Questions.FindPublicAsync(question.Id, default).Returns(question);
        _d.Work.TryCommitVoteAsync(default).Returns(_ =>
        {
            Assert.Equal(1, question.VoteCount);
            _d.Votes.Received(1).Add(Arg.Is<QuestionVote>(v => v.QuestionId == question.Id && v.IpAddress == TestDoubles.Ip));
            return Task.FromResult(false);
        });

        await Assert.ThrowsAsync<DuplicateVoteException>(() => new VoteService(_d.Work, _d.Request).VoteAsync(question.Id));
        await _d.Work.Received(1).TryCommitVoteAsync(default);
        await _d.Work.DidNotReceive().CommitAsync(default);
    }

    [Fact]
    public async Task Repeated_unvote_is_a_no_op_after_first_removal()
    {
        var question = Question();
        question.AddVote();
        var vote = new QuestionVote { QuestionId = question.Id, IpAddress = TestDoubles.Ip };
        _d.Questions.FindPublicAsync(question.Id, default).Returns(question);
        _d.Votes.FindAsync(question.Id, TestDoubles.Ip, default).Returns(vote, (QuestionVote?)null);
        var service = new VoteService(_d.Work, _d.Request);

        Assert.Equal(0, await service.UnvoteAsync(question.Id));
        Assert.Equal(0, await service.UnvoteAsync(question.Id));
        _d.Votes.Received(1).Remove(vote);
        await _d.Work.Received(1).CommitAsync(default);
    }

    private static Question Question() => new() { TargetUserId = Guid.NewGuid(), Content = "text" };
}
