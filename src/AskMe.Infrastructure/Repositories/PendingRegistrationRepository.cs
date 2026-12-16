using AskMe.Domain.Entities;
using AskMe.Domain.Interfaces.Repositories;
using AskMe.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AskMe.Infrastructure.Repositories;

internal sealed class PendingRegistrationRepository(ApplicationDbContext db)
    : GenericRepository<PendingRegistration>(db), IPendingRegistrationRepository
{
    public Task<PendingRegistration?> FindByEmailAsync(string email, CancellationToken ct) =>
        Entities.FirstOrDefaultAsync(p => p.Email == email, ct);
}
