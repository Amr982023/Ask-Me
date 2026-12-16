using AskMe.Domain.Entities;

namespace AskMe.Domain.Persistence;

public sealed record RepositoryPage<T>(IReadOnlyList<T> Items, int TotalCount);

public sealed record QuestionReadModel(
    Guid Id, string Content, bool IsAnonymous, int VoteCount, DateTime CreatedAt, bool IsVisible,
    string? AuthorUsername, string? AuthorDisplayName, bool HasVoted,
    Answer? Answer, Answer? ReferencedAnswer, Guid? ReferencedAnswerQuestionId,
    string? ReferencedAnswerQuestionContent, List<QuestionFollowUp> FollowUps);

public sealed record AdminQuestionReadModel(Guid Id, string TargetUsername, string Content,
    bool IsAnonymous, bool IsVisible, bool IsDeleted, int VoteCount, DateTime CreatedAt);

public sealed record OwnedAnswerReadModel(Guid Id, Guid QuestionId, string QuestionContent, string AnswerContent);
