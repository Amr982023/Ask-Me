namespace AskMe.Domain.ReadModels;

public sealed record AdminQuestionReadModel(
    Guid Id, string TargetUsername, string Content, bool IsAnonymous,
    bool IsVisible, bool IsDeleted, int VoteCount, DateTime CreatedAt);
