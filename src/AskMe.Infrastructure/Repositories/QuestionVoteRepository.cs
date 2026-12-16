using AskMe.Domain.Entities;
using AskMe.Domain.Interfaces.Repositories;
using AskMe.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AskMe.Infrastructure.Repositories;

internal sealed class QuestionVoteRepository(ApplicationDbContext db) : GenericRepository<QuestionVote>(db), IQuestionVoteRepository
{
    public Task<bool> ExistsAsync(Guid questionId, string ip, CancellationToken ct) =>
        Entities.AnyAsync(v => v.QuestionId == questionId && v.IpAddress == ip, ct);

    public Task<QuestionVote?> FindAsync(Guid questionId, string ip, CancellationToken ct) =>
        Entities.FirstOrDefaultAsync(v => v.QuestionId == questionId && v.IpAddress == ip, ct);
}
