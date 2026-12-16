namespace AskMe.Domain.ReadModels;

public sealed record AnswerSummaryReadModel(Guid AnswerId, Guid QuestionId, string QuestionContent, string AnswerContent);
