using AskMe.Domain.Entities;

namespace AskMe.Domain.Repositories;

public interface IPendingRegistrationRepository : IGenericRepository<PendingRegistration>
{
    Task<PendingRegistration?> GetByEmailAsync(string email, CancellationToken ct = default);
}
