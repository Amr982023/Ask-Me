using AskMe.Domain.Entities;

namespace AskMe.Domain.Interfaces.Repositories;

public interface IBlockedIpRepository : IGenericRepository<BlockedIp>
{
    Task<bool> ExistsAsync(string ip, CancellationToken ct);
    Task<IReadOnlyList<BlockedIp>> ReadAllNewestFirstAsync(CancellationToken ct);
}
