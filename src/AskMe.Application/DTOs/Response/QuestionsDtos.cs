namespace AskMe.Application.DTOs.Response;

public record QuestionDto(
    Guid Id,
    string Content,
    bool IsAnonymous,
    string? AuthorUsername,
    string? AuthorDisplayName,
    int VoteCount,
    bool HasVoted,
    DateTime CreatedAt,
    bool IsVisible,
    AnswerDto? Answer,
    List<FollowUpDto> FollowUps
);

public record ReferencedAnswerDto(Guid AnswerId, Guid QuestionId, string QuestionContent, string AnswerContent);

public record AnswerDto(
    Guid Id, string Content, string? ImageUrl, string? YoutubeEmbedUrl,
    DateTime CreatedAt, ReferencedAnswerDto? ReferencedAnswer
);

public record FollowUpDto(Guid Id, string Content, DateTime CreatedAt);

/// For the "reference a previous answer" picker when answering a new question.
public record MyAnswerSummaryDto(Guid AnswerId, Guid QuestionId, string QuestionContent, string AnswerContent);
