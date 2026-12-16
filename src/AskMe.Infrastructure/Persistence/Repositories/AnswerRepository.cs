using AskMe.Domain.Entities;
using AskMe.Domain.ReadModels;
using AskMe.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AskMe.Infrastructure.Persistence.Repositories;

public class AnswerRepository : GenericRepository<Answer>, IAnswerRepository
{
    public AnswerRepository(ApplicationDbContext db) : base(db) { }

    public Task<bool> IsOwnedByTargetUserAsync(Guid answerId, Guid ownerId, CancellationToken ct = default)
        => Db.Answers.AsNoTracking().AnyAsync(a => a.Id == answerId && a.Question!.TargetUserId == ownerId, ct);

    public async Task<IReadOnlyList<AnswerSummaryReadModel>> GetRecentSummariesAsync(
        Guid ownerId, string? search, int take, CancellationToken ct = default)
    {
        var query = Db.Answers.AsNoTracking().Where(a => a.Question!.TargetUserId == ownerId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            query = query.Where(a => a.Content.Contains(s) || a.Question!.Content.Contains(s));
        }

        return await query
            .OrderByDescending(a => a.CreatedAt)
            .Take(take)
            .Select(a => new AnswerSummaryReadModel(a.Id, a.QuestionId, a.Question!.Content, a.Content))
            .ToListAsync(ct);
    }

    public Task<int> CountAsync(CancellationToken ct = default) => Db.Answers.CountAsync(ct);
}
