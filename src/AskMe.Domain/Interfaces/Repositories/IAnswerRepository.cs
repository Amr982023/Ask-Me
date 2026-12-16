using AskMe.Domain.Entities;
using AskMe.Domain.Projections;

namespace AskMe.Domain.Interfaces.Repositories;

public interface IAnswerRepository : IGenericRepository<Answer>
{
    Task<bool> IsOwnedByAsync(Guid id, Guid ownerId, CancellationToken ct);
    Task<IReadOnlyList<OwnedAnswerReadModel>> ReadOwnedSummariesAsync(Guid ownerId, string? search, CancellationToken ct);
    Task<int> CountAsync(CancellationToken ct);
}
