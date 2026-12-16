using AskMe.Application.Common.Models;
using AskMe.Application.Questions;

namespace AskMe.Application.Services.Interfaces;

public interface IQuestionService
{
    Task<Guid> SubmitQuestionAsync(
        string targetUsername, SubmitQuestionRequest request, Guid? authenticatedUserId, CancellationToken ct = default);
    Task<PagedResult<QuestionDto>> GetPublicFeedAsync(
        string username, int page, int pageSize, string? viewerIp, QuestionSort sort, string? search, CancellationToken ct = default);
    Task<QuestionDto> GetQuestionDetailAsync(Guid id, string? viewerIp, CancellationToken ct = default);
    Task<PagedResult<QuestionDto>> GetMyQuestionsAsync(
        Guid ownerId, int page, int pageSize, QuestionSort sort, CancellationToken ct = default);
    Task HideQuestionAsync(Guid questionId, Guid ownerId, CancellationToken ct = default);
    Task UnhideQuestionAsync(Guid questionId, Guid ownerId, CancellationToken ct = default);
    Task DeleteQuestionAsync(Guid questionId, Guid ownerId, CancellationToken ct = default);
    Task AnswerQuestionAsync(Guid questionId, Guid ownerId, SubmitAnswerRequest request, CancellationToken ct = default);
    Task<List<MyAnswerSummaryDto>> GetMyAnswersAsync(Guid ownerId, string? search, CancellationToken ct = default);
    Task<FollowUpDto> SubmitFollowUpAsync(Guid questionId, SubmitFollowUpRequest request, CancellationToken ct = default);
    Task<string> UploadAnswerImageAsync(Stream content, string fileName, string contentType, CancellationToken ct = default);
    string GetShareTargetUrl(Guid id);
}
