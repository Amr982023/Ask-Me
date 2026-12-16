using AskMe.Domain.Entities;

namespace AskMe.Domain.ReadModels;

// Read-side shape returned by IQuestionRepository for every question query
// path, so Application never has to build EF projections itself.
public sealed record QuestionReadModel(
    Guid Id, string Content, bool IsAnonymous, int VoteCount, DateTime CreatedAt, bool IsVisible,
    string? AuthorUsername, string? AuthorDisplayName, bool HasVoted,
    Answer? Answer, Answer? ReferencedAnswer, Guid? ReferencedAnswerQuestionId,
    string? ReferencedAnswerQuestionContent, List<QuestionFollowUp> FollowUps);
