using AskMe.Domain.Entities;
using AskMe.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AskMe.Infrastructure.Persistence.Repositories;

public class BlockedIpRepository : GenericRepository<BlockedIp>, IBlockedIpRepository
{
    public BlockedIpRepository(ApplicationDbContext db) : base(db) { }

    public Task<bool> IsBlockedAsync(string ipAddress, CancellationToken ct = default)
        => Db.BlockedIps.AnyAsync(b => b.IpAddress == ipAddress, ct);

    public async Task<IReadOnlyList<BlockedIp>> GetAllNewestFirstAsync(CancellationToken ct = default)
    {
        return await Db.BlockedIps.AsNoTracking()
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync(ct);
    }
}
