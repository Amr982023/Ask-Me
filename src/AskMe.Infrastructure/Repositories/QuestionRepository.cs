using AskMe.Domain.Projections;
using AskMe.Infrastructure.Persistence;
using AskMe.Domain.Entities;
using AskMe.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AskMe.Infrastructure.Repositories;

internal sealed class QuestionRepository(ApplicationDbContext db) : GenericRepository<Question>(db), IQuestionRepository
{
    public async Task<RepositoryPage<QuestionReadModel>> ReadPublicFeedAsync(Guid targetId, int page, int pageSize, string? viewerIp, bool recentFirst, string? search, CancellationToken ct)
    {
        var baseQuery = Entities.AsNoTracking()
            .Where(q => q.TargetUserId == targetId && q.IsVisible && !q.IsDeleted);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            baseQuery = baseQuery.Where(q => q.Content.Contains(s) || (q.Answer != null && q.Answer.Content.Contains(s)));
        }

        var total = await baseQuery.CountAsync(ct);

        var sorted = recentFirst
            ? baseQuery.OrderByDescending(q => q.CreatedAt)
            : baseQuery.OrderByDescending(q => q.VoteCount).ThenByDescending(q => q.CreatedAt);

        var projected = await sorted
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(q => new QuestionReadModel(
                q.Id, q.Content, q.IsAnonymous, q.VoteCount, q.CreatedAt, q.IsVisible,
                q.IsAnonymous ? null : (q.AuthorUserId != null ? q.AuthorUser!.Username : null),
                q.IsAnonymous ? null : (q.AuthorUserId != null ? q.AuthorUser!.DisplayName : null),
                viewerIp != null && q.Votes.Any(v => v.IpAddress == viewerIp),
                q.Answer,
                q.Answer != null ? q.Answer.ReferencedAnswer : null,
                q.Answer != null && q.Answer.ReferencedAnswer != null ? q.Answer.ReferencedAnswer.QuestionId : (Guid?)null,
                q.Answer != null && q.Answer.ReferencedAnswer != null ? q.Answer.ReferencedAnswer.Question!.Content : null,
                q.FollowUps.OrderBy(f => f.CreatedAt).ToList()))
            .ToListAsync(ct);

        return new RepositoryPage<QuestionReadModel>(projected, total);
    }

    public async Task<RepositoryPage<QuestionReadModel>> ReadOwnerFeedAsync(Guid ownerId, int page, int pageSize, bool recentFirst, CancellationToken ct)
    {
        var baseQuery = Entities.AsNoTracking()
            .Where(q => q.TargetUserId == ownerId && !q.IsDeleted);

        var total = await baseQuery.CountAsync(ct);

        var sorted = recentFirst
            ? baseQuery.OrderByDescending(q => q.CreatedAt)
            : baseQuery.OrderByDescending(q => q.VoteCount).ThenByDescending(q => q.CreatedAt);

        var projected = await sorted
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(q => new QuestionReadModel(
                q.Id, q.Content, q.IsAnonymous, q.VoteCount, q.CreatedAt, q.IsVisible,
                q.IsAnonymous ? null : (q.AuthorUserId != null ? q.AuthorUser!.Username : null),
                q.IsAnonymous ? null : (q.AuthorUserId != null ? q.AuthorUser!.DisplayName : null),
                false,
                q.Answer,
                q.Answer != null ? q.Answer.ReferencedAnswer : null,
                q.Answer != null && q.Answer.ReferencedAnswer != null ? q.Answer.ReferencedAnswer.QuestionId : (Guid?)null,
                q.Answer != null && q.Answer.ReferencedAnswer != null ? q.Answer.ReferencedAnswer.Question!.Content : null,
                q.FollowUps.OrderBy(f => f.CreatedAt).ToList()))
            .ToListAsync(ct);

        return new RepositoryPage<QuestionReadModel>(projected, total);
    }

    public async Task<QuestionDetailReadModel?> ReadPublicDetailAsync(Guid id, string? viewerIp, CancellationToken ct)
    {
        // One round trip, and only the fields the response needs. Votes are
        // reduced to the viewer's own boolean in SQL instead of materializing
        // every vote row, so a popular question no longer multiplies rows
        // across Votes x FollowUps the way the previous Include-based read did.
        return await Entities.AsNoTracking()
            .Where(x => x.Id == id && x.IsVisible && !x.IsDeleted)
            .Select(x => new QuestionDetailReadModel(
                x.Id, x.Content, x.IsAnonymous, x.VoteCount, x.CreatedAt, x.IsVisible,
                x.IsAnonymous ? null : (x.AuthorUserId != null ? x.AuthorUser!.Username : null),
                x.IsAnonymous ? null : (x.AuthorUserId != null ? x.AuthorUser!.DisplayName : null),
                viewerIp != null && x.Votes.Any(v => v.IpAddress == viewerIp),
                x.Answer == null ? null : new AnswerReadModel(
                    x.Answer.Id, x.Answer.Content, x.Answer.ImageKey, x.Answer.YoutubeUrl, x.Answer.CreatedAt,
                    x.Answer.ReferencedAnswer == null ? null : new ReferencedAnswerReadModel(
                        x.Answer.ReferencedAnswer.Id,
                        x.Answer.ReferencedAnswer.QuestionId,
                        x.Answer.ReferencedAnswer.Question!.Content,
                        x.Answer.ReferencedAnswer.Content)),
                x.FollowUps.OrderBy(f => f.CreatedAt)
                    .Select(f => new FollowUpReadModel(f.Id, f.Content, f.CreatedAt)).ToList()))
            .FirstOrDefaultAsync(ct);
    }

    public async Task<RepositoryPage<AdminQuestionReadModel>> ReadAdminPageAsync(int page, int pageSize, CancellationToken ct)
    {
        var baseQuery = Entities.AsNoTracking().Include(q => q.TargetUser);
        var total = await baseQuery.CountAsync(ct);

        var items = await baseQuery
            .OrderByDescending(q => q.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(q => new AdminQuestionReadModel(
                q.Id, q.TargetUser!.Username, q.Content, q.IsAnonymous,
                q.IsVisible, q.IsDeleted, q.VoteCount, q.CreatedAt))
            .ToListAsync(ct);

        return new RepositoryPage<AdminQuestionReadModel>(items, total);
    }

    public Task<Question?> FindPublicAsync(Guid id, CancellationToken ct) =>
        Entities.FirstOrDefaultAsync(q => q.Id == id && q.IsVisible && !q.IsDeleted, ct);

    public Task<Question?> FindWithAnswerAsync(Guid id, CancellationToken ct) =>
        Entities.Include(q => q.Answer).FirstOrDefaultAsync(q => q.Id == id, ct);

    public Task<bool> IsPublicAsync(Guid id, CancellationToken ct) =>
        Entities.AnyAsync(q => q.Id == id && q.IsVisible && !q.IsDeleted, ct);

    public async Task<IReadOnlyDictionary<Guid, int>> CountByTargetUserAsync(List<Guid> userIds, CancellationToken ct)
    {
        var counts = await Entities
            .Where(q => userIds.Contains(q.TargetUserId) && !q.IsDeleted)
            .GroupBy(q => q.TargetUserId)
            .Select(g => new { UserId = g.Key, Count = g.Count() })
            .ToListAsync(ct);
        return counts.ToDictionary(x => x.UserId, x => x.Count);
    }

    public Task<int> CountNotDeletedAsync(CancellationToken ct) => Entities.CountAsync(q => !q.IsDeleted, ct);

    public Task<int> CountHiddenNotDeletedAsync(CancellationToken ct) =>
        Entities.CountAsync(q => !q.IsVisible && !q.IsDeleted, ct);

    public Task<int> CountRecentNotDeletedAsync(DateTime since, CancellationToken ct) =>
        Entities.CountAsync(q => q.CreatedAt >= since && !q.IsDeleted, ct);

    public async Task<(int Questions, int Answers, int Votes)> ReadProfileCountsAsync(Guid userId, CancellationToken ct)
    {
        var visibleQuestions = Entities.AsNoTracking()
            .Where(q => q.TargetUserId == userId && q.IsVisible && !q.IsDeleted);
        var questionCount = await visibleQuestions.CountAsync(ct);
        var totalAnswers = await visibleQuestions.CountAsync(q => q.Answer != null, ct);
        var totalVotes = await visibleQuestions.SumAsync(q => (int?)q.VoteCount, ct) ?? 0;
        return (questionCount, totalAnswers, totalVotes);
    }
}
