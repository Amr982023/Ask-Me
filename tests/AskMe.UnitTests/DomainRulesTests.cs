using AskMe.Domain.Entities;
using AskMe.Domain.Enums;

namespace AskMe.UnitTests;

public class DomainRulesTests
{
    [Fact]
    public void Question_ownership_and_visibility_follow_domain_rules()
    {
        var owner = Guid.NewGuid();
        var question = new Question { TargetUserId = owner, Content = "A test question" };

        Assert.True(question.IsOwnedBy(owner));
        Assert.False(question.IsOwnedBy(Guid.NewGuid()));
        Assert.True(question.IsVisible);
        question.Hide();
        Assert.False(question.IsVisible);
        question.Unhide();
        Assert.True(question.IsVisible);
        question.MarkDeleted();
        Assert.True(question.IsDeleted);
        Assert.False(question.IsVisible);
    }

    [Fact]
    public void Vote_counter_cannot_fall_below_zero()
    {
        var question = new Question { TargetUserId = Guid.NewGuid(), Content = "A test question" };
        question.AddVote();
        Assert.Equal(1, question.VoteCount);
        question.RemoveVote();
        question.RemoveVote();
        Assert.Equal(0, question.VoteCount);
    }

    [Theory]
    [InlineData(UserRole.User, false)]
    [InlineData(UserRole.Admin, true)]
    public void IsAdmin_reflects_the_domain_role(UserRole role, bool expected)
    {
        var user = new User { Username = "test_user", Email = "user@example.test", Role = role };
        Assert.Equal(expected, user.IsAdmin);
    }
}
