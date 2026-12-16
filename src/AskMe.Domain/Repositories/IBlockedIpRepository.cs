using AskMe.Domain.Entities;

namespace AskMe.Domain.Repositories;

public interface IBlockedIpRepository : IGenericRepository<BlockedIp>
{
    Task<bool> IsBlockedAsync(string ipAddress, CancellationToken ct = default);
    Task<IReadOnlyList<BlockedIp>> GetAllNewestFirstAsync(CancellationToken ct = default);
}
