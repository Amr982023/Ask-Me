using AskMe.Domain.Entities;
using AskMe.Domain.Interfaces.Repositories;
using AskMe.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AskMe.Infrastructure.Repositories;

internal sealed class QuestionSecurityMetadataRepository(ApplicationDbContext db)
    : GenericRepository<QuestionSecurityMetadata>(db), IQuestionSecurityMetadataRepository
{
    public Task<QuestionSecurityMetadata?> ReadByQuestionIdAsync(Guid questionId, CancellationToken ct) =>
        Entities.AsNoTracking().FirstOrDefaultAsync(m => m.QuestionId == questionId, ct);
}
