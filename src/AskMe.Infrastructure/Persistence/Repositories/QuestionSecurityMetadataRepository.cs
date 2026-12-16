using AskMe.Domain.Entities;
using AskMe.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AskMe.Infrastructure.Persistence.Repositories;

public class QuestionSecurityMetadataRepository : GenericRepository<QuestionSecurityMetadata>, IQuestionSecurityMetadataRepository
{
    public QuestionSecurityMetadataRepository(ApplicationDbContext db) : base(db) { }

    public Task<QuestionSecurityMetadata?> GetByQuestionIdAsync(Guid questionId, CancellationToken ct = default)
        => Db.QuestionSecurityMetadata.AsNoTracking().FirstOrDefaultAsync(m => m.QuestionId == questionId, ct);
}
