using AskMe.Domain.Entities;
using AskMe.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AskMe.Infrastructure.Persistence.Repositories;

public class QuestionVoteRepository : GenericRepository<QuestionVote>, IQuestionVoteRepository
{
    public QuestionVoteRepository(ApplicationDbContext db) : base(db) { }

    public Task<bool> ExistsAsync(Guid questionId, string ipAddress, CancellationToken ct = default)
        => Db.QuestionVotes.AnyAsync(v => v.QuestionId == questionId && v.IpAddress == ipAddress, ct);

    public Task<QuestionVote?> GetAsync(Guid questionId, string ipAddress, CancellationToken ct = default)
        => Db.QuestionVotes.FirstOrDefaultAsync(v => v.QuestionId == questionId && v.IpAddress == ipAddress, ct);
}
