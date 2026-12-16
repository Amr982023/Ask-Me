using AskMe.Domain.Entities;

namespace AskMe.Domain.Repositories;

public interface IQuestionSecurityMetadataRepository : IGenericRepository<QuestionSecurityMetadata>
{
    Task<QuestionSecurityMetadata?> GetByQuestionIdAsync(Guid questionId, CancellationToken ct = default);
}
