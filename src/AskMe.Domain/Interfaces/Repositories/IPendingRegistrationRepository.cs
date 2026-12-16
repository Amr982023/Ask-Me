using AskMe.Domain.Entities;

namespace AskMe.Domain.Interfaces.Repositories;

public interface IPendingRegistrationRepository : IGenericRepository<PendingRegistration>
{
    Task<PendingRegistration?> FindByEmailAsync(string email, CancellationToken ct);
}
