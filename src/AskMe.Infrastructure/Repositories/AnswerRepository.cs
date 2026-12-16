using AskMe.Domain.Projections;
using AskMe.Domain.Entities;
using AskMe.Domain.Interfaces.Repositories;
using AskMe.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AskMe.Infrastructure.Repositories;

internal sealed class AnswerRepository(ApplicationDbContext db) : GenericRepository<Answer>(db), IAnswerRepository
{
    public Task<bool> IsOwnedByAsync(Guid id, Guid ownerId, CancellationToken ct) =>
        Entities.AsNoTracking().AnyAsync(a => a.Id == id && a.Question!.TargetUserId == ownerId, ct);

    public async Task<IReadOnlyList<OwnedAnswerReadModel>> ReadOwnedSummariesAsync(Guid ownerId, string? search, CancellationToken ct)
    {
        var query = Entities.AsNoTracking().Where(a => a.Question!.TargetUserId == ownerId);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            query = query.Where(a => a.Content.Contains(s) || a.Question!.Content.Contains(s));
        }

        return await query.OrderByDescending(a => a.CreatedAt).Take(20)
            .Select(a => new OwnedAnswerReadModel(a.Id, a.QuestionId, a.Question!.Content, a.Content))
            .ToListAsync(ct);
    }

    public Task<int> CountAsync(CancellationToken ct) => Entities.CountAsync(ct);
}
