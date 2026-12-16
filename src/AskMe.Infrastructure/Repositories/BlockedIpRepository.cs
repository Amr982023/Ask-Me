using AskMe.Domain.Entities;
using AskMe.Domain.Interfaces.Repositories;
using AskMe.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AskMe.Infrastructure.Repositories;

internal sealed class BlockedIpRepository(ApplicationDbContext db) : GenericRepository<BlockedIp>(db), IBlockedIpRepository
{
    public Task<bool> ExistsAsync(string ip, CancellationToken ct) => Entities.AnyAsync(b => b.IpAddress == ip, ct);

    public async Task<IReadOnlyList<BlockedIp>> ReadAllNewestFirstAsync(CancellationToken ct) =>
        await Entities.AsNoTracking().OrderByDescending(b => b.CreatedAt).ToListAsync(ct);
}
