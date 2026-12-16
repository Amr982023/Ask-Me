using AskMe.Application.Common.Exceptions;
using AskMe.Application.Common.Interfaces;
using AskMe.Application.Common.Models;
using AskMe.Application.Questions;
using AskMe.Application.Services.Interfaces;
using AskMe.Domain.Common;
using AskMe.Domain.Entities;
using AskMe.Domain.Enums;
using AskMe.Domain.ReadModels;
using AskMe.Domain.Repositories;

namespace AskMe.Application.Services.Implementations;

public class QuestionService : IQuestionService
{
    private readonly IUnitOfWork _uow;
    private readonly IRequestContextService _requestContext;
    private readonly IFileStorageService _storage;

    private const int MaxContentLength = 1000;
    private const int MaxFollowUpLength = 500;
    private const int MyAnswersLimit = 20;

    public QuestionService(IUnitOfWork uow, IRequestContextService requestContext, IFileStorageService storage)
    {
        _uow = uow;
        _requestContext = requestContext;
        _storage = storage;
    }

    public async Task<Guid> SubmitQuestionAsync(
        string targetUsername, SubmitQuestionRequest request, Guid? authenticatedUserId, CancellationToken ct = default)
    {
        var content = request.Content?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(content))
            throw new ValidationException("Question content is required.");
        if (content.Length > MaxContentLength)
            throw new ValidationException($"Question content must be {MaxContentLength} characters or fewer.");

        var uname = targetUsername.Trim().ToLowerInvariant();
        var target = await _uow.Users.GetByUsernameAsync(uname, ct)
            ?? throw new NotFoundException("User", targetUsername);

        var question = new Question
        {
            TargetUserId = target.Id,
            AuthorUserId = request.IsAnonymous ? null : authenticatedUserId,
            Content = content,
            IsAnonymous = request.IsAnonymous,
        };
        _uow.Questions.Add(question);

        var security = new QuestionSecurityMetadata
        {
            QuestionId = question.Id,
            Question = question,
            SourceIp = _requestContext.IpAddress,
            UserAgent = _requestContext.UserAgent,
            AuthenticatedUserId = authenticatedUserId,
        };
        _uow.SecurityMetadata.Add(security);

        await _uow.SaveChangesAsync(ct);
        return question.Id;
    }

    public async Task<PagedResult<QuestionDto>> GetPublicFeedAsync(
        string username, int page, int pageSize, string? viewerIp, QuestionSort sort, string? search, CancellationToken ct = default)
    {
        page = page < 1 ? 1 : page;
        pageSize = pageSize is < 1 or > 50 ? 20 : pageSize;

        var uname = username.Trim().ToLowerInvariant();
        var target = await _uow.Users.GetByUsernameAsync(uname, ct)
            ?? throw new NotFoundException("User", username);

        var result = await _uow.Questions.GetPublicFeedAsync(
            target.Id, page, pageSize, viewerIp, ToSortOrder(sort), search, ct);

        return ToPagedResult(result, page, pageSize);
    }

    public async Task<QuestionDto> GetQuestionDetailAsync(Guid id, string? viewerIp, CancellationToken ct = default)
    {
        var question = await _uow.Questions.GetVisibleDetailAsync(id, viewerIp, ct)
            ?? throw new NotFoundException("Question", id);

        return MapToDto(question);
    }

    public async Task<PagedResult<QuestionDto>> GetMyQuestionsAsync(
        Guid ownerId, int page, int pageSize, QuestionSort sort, CancellationToken ct = default)
    {
        page = page < 1 ? 1 : page;
        pageSize = pageSize is < 1 or > 50 ? 20 : pageSize;

        var result = await _uow.Questions.GetOwnerQuestionsAsync(ownerId, page, pageSize, ToSortOrder(sort), ct);

        return ToPagedResult(result, page, pageSize);
    }

    private async Task<Question> GetOwnedQuestionAsync(Guid questionId, Guid ownerId, CancellationToken ct)
    {
        var q = await _uow.Questions.GetByIdAsync(questionId, ct)
            ?? throw new NotFoundException("Question", questionId);

        if (!q.IsOwnedBy(ownerId))
            throw new ForbiddenException("You can only manage questions sent to your own profile.");

        return q;
    }

    public async Task HideQuestionAsync(Guid questionId, Guid ownerId, CancellationToken ct = default)
    {
        var q = await GetOwnedQuestionAsync(questionId, ownerId, ct);
        q.Hide();
        await _uow.SaveChangesAsync(ct);
    }

    public async Task UnhideQuestionAsync(Guid questionId, Guid ownerId, CancellationToken ct = default)
    {
        var q = await GetOwnedQuestionAsync(questionId, ownerId, ct);
        q.Unhide();
        await _uow.SaveChangesAsync(ct);
    }

    public async Task DeleteQuestionAsync(Guid questionId, Guid ownerId, CancellationToken ct = default)
    {
        var q = await GetOwnedQuestionAsync(questionId, ownerId, ct);
        q.MarkDeleted();
        await _uow.SaveChangesAsync(ct);
    }

    public async Task AnswerQuestionAsync(Guid questionId, Guid ownerId, SubmitAnswerRequest request, CancellationToken ct = default)
    {
        var q = await _uow.Questions.GetByIdWithAnswerAsync(questionId, ct)
            ?? throw new NotFoundException("Question", questionId);

        if (!q.IsOwnedBy(ownerId))
            throw new ForbiddenException("You can only answer questions sent to your own profile.");

        var content = request.Content?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(content))
            throw new ValidationException("Answer content is required.");
        if (content.Length > MaxContentLength)
            throw new ValidationException($"Answer content must be {MaxContentLength} characters or fewer.");

        var youtubeUrl = NormalizeYoutubeUrl(request.YoutubeUrl);

        if (request.ReferencedAnswerId is { } refId)
        {
            var validReference = await _uow.Answers.IsOwnedByTargetUserAsync(refId, ownerId, ct);
            if (!validReference)
                throw new ValidationException("You can only reference one of your own previous answers.");
        }

        if (q.Answer is null)
        {
            _uow.Answers.Add(new Answer
            {
                QuestionId = q.Id,
                Content = content,
                ImageKey = request.ImageKey,
                YoutubeUrl = youtubeUrl,
                ReferencedAnswerId = request.ReferencedAnswerId,
            });
        }
        else
        {
            q.Answer.Update(content, request.ImageKey, youtubeUrl, request.ReferencedAnswerId);
        }

        await _uow.SaveChangesAsync(ct);
    }

    public async Task<List<MyAnswerSummaryDto>> GetMyAnswersAsync(Guid ownerId, string? search, CancellationToken ct = default)
    {
        var summaries = await _uow.Answers.GetRecentSummariesAsync(ownerId, search, MyAnswersLimit, ct);

        return summaries
            .Select(a => new MyAnswerSummaryDto(a.AnswerId, a.QuestionId, a.QuestionContent, a.AnswerContent))
            .ToList();
    }

    public async Task<FollowUpDto> SubmitFollowUpAsync(Guid questionId, SubmitFollowUpRequest request, CancellationToken ct = default)
    {
        var content = request.Content?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(content))
            throw new ValidationException("Follow-up content is required.");
        if (content.Length > MaxFollowUpLength)
            throw new ValidationException($"Follow-up must be {MaxFollowUpLength} characters or fewer.");

        var exists = await _uow.Questions.VisibleExistsAsync(questionId, ct);
        if (!exists)
            throw new NotFoundException("Question", questionId);

        var followUp = new QuestionFollowUp { QuestionId = questionId, Content = content };
        _uow.FollowUps.Add(followUp);
        await _uow.SaveChangesAsync(ct);

        return new FollowUpDto(followUp.Id, followUp.Content, followUp.CreatedAt);
    }

    public async Task<string> UploadAnswerImageAsync(Stream content, string fileName, string contentType, CancellationToken ct = default)
        => await _storage.UploadAsync(content, fileName, contentType, ct);

    // ---------------- Mapping ----------------

    private static QuestionSortOrder ToSortOrder(QuestionSort sort)
        => sort == QuestionSort.Recent ? QuestionSortOrder.Recent : QuestionSortOrder.Votes;

    private PagedResult<QuestionDto> ToPagedResult(PagedList<QuestionReadModel> result, int page, int pageSize)
    {
        var dtos = result.Items.Select(MapToDto).ToList();
        return new PagedResult<QuestionDto> { Items = dtos, Page = page, PageSize = pageSize, TotalCount = result.TotalCount };
    }

    private QuestionDto MapToDto(QuestionReadModel q)
    {
        var answer = q.Answer;

        AnswerDto? answerDto = answer is null ? null : new AnswerDto(
            answer.Id,
            answer.Content,
            answer.ImageKey is null ? null : _storage.GetPublicUrl(answer.ImageKey),
            ToYoutubeEmbedUrl(answer.YoutubeUrl),
            answer.CreatedAt,
            q.ReferencedAnswer is null ? null : new ReferencedAnswerDto(
                q.ReferencedAnswer.Id, q.ReferencedAnswerQuestionId!.Value,
                q.ReferencedAnswerQuestionContent!, q.ReferencedAnswer.Content)
        );

        var followUps = q.FollowUps.Select(f => new FollowUpDto(f.Id, f.Content, f.CreatedAt)).ToList();

        return new QuestionDto(
            q.Id, q.Content, q.IsAnonymous, q.AuthorUsername, q.AuthorDisplayName,
            q.VoteCount, q.HasVoted, q.CreatedAt, q.IsVisible, answerDto, followUps);
    }

    private static string? NormalizeYoutubeUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return null;
        var trimmed = url.Trim();
        var isYoutube = trimmed.Contains("youtube.com", StringComparison.OrdinalIgnoreCase)
            || trimmed.Contains("youtu.be", StringComparison.OrdinalIgnoreCase);
        if (!isYoutube)
            throw new ValidationException("That doesn't look like a YouTube link.");
        return trimmed;
    }

    /// Converts any common YouTube URL shape into an embeddable iframe src.
    private static string? ToYoutubeEmbedUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return null;

        string? videoId = null;
        if (Uri.TryCreate(url, UriKind.Absolute, out var uri))
        {
            if (uri.Host.Contains("youtu.be", StringComparison.OrdinalIgnoreCase))
                videoId = uri.AbsolutePath.Trim('/');
            else if (uri.AbsolutePath.Contains("/embed/", StringComparison.OrdinalIgnoreCase))
                videoId = uri.AbsolutePath.Split('/').Last();
            else
                videoId = GetQueryParam(uri.Query, "v");
        }

        return string.IsNullOrEmpty(videoId) ? null : $"https://www.youtube.com/embed/{videoId}";
    }

    // Deliberately not using System.Web.HttpUtility/Microsoft.AspNetCore.WebUtilities
    // here - neither is guaranteed available in a plain class library target,
    // and a YouTube "v" param is simple enough not to need either.
    private static string? GetQueryParam(string query, string key)
    {
        var q = query.TrimStart('?');
        foreach (var pair in q.Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var parts = pair.Split('=', 2);
            if (parts.Length == 2 && Uri.UnescapeDataString(parts[0]) == key)
                return Uri.UnescapeDataString(parts[1]);
        }
        return null;
    }
}
