using AskMe.Domain.Entities;

namespace AskMe.Domain.Interfaces.Repositories;

public interface IQuestionSecurityMetadataRepository : IGenericRepository<QuestionSecurityMetadata>
{
    Task<QuestionSecurityMetadata?> ReadByQuestionIdAsync(Guid questionId, CancellationToken ct);
}
