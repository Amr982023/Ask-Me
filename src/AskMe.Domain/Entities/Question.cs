using AskMe.Domain.Common;

namespace AskMe.Domain.Entities;

public class Question : BaseEntity
{
    public required Guid TargetUserId { get; set; }
    public User? TargetUser { get; set; }

    public Guid? AuthorUserId { get; set; }
    public User? AuthorUser { get; set; }

    public required string Content { get; set; }
    public bool IsAnonymous { get; set; }
    public bool IsVisible { get; set; } = true;
    public bool IsDeleted { get; set; } = false;

    public int VoteCount { get; set; } = 0;

    public Answer? Answer { get; set; }
    public QuestionSecurityMetadata? SecurityMetadata { get; set; }
    public ICollection<QuestionVote> Votes { get; set; } = new List<QuestionVote>();
    public ICollection<QuestionFollowUp> FollowUps { get; set; } = new List<QuestionFollowUp>();

    // ---- Domain behavior ----

    public bool IsOwnedBy(Guid userId) => TargetUserId == userId;

    public void Hide() => IsVisible = false;

    public void Unhide() => IsVisible = true;

    // Soft delete: the row (and its audit history) is kept, just hidden everywhere.
    public void MarkDeleted()
    {
        IsDeleted = true;
        IsVisible = false;
    }

    public void AddVote() => VoteCount += 1;

    // Never goes below zero, even if a retry/race removes a vote twice.
    public void RemoveVote() => VoteCount = Math.Max(0, VoteCount - 1);
}
