namespace AskMe.Application.DTOs.Request;

public record SubmitQuestionRequest(string Content, bool IsAnonymous);

public record SubmitAnswerRequest(string Content, string? ImageKey, string? YoutubeUrl, Guid? ReferencedAnswerId);

public record SubmitFollowUpRequest(string Content);
