using AskMe.Domain.Entities;
using AskMe.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AskMe.Infrastructure.Persistence.Repositories;

public class PendingRegistrationRepository : GenericRepository<PendingRegistration>, IPendingRegistrationRepository
{
    public PendingRegistrationRepository(ApplicationDbContext db) : base(db) { }

    public Task<PendingRegistration?> GetByEmailAsync(string email, CancellationToken ct = default)
        => Db.PendingRegistrations.FirstOrDefaultAsync(p => p.Email == email, ct);
}
