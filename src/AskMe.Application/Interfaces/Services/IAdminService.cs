using AskMe.Application.DTOs.Request;
using AskMe.Application.DTOs.Response;

namespace AskMe.Application.Interfaces.Services;

public interface IAdminService
{
    Task<PagedResult<AdminQuestionDto>> GetAllQuestionsAsync(int page, int pageSize, CancellationToken ct = default);
    Task SetVisibilityAsync(Guid adminId, Guid questionId, bool isVisible, CancellationToken ct = default);
    Task DeleteAsync(Guid adminId, Guid questionId, CancellationToken ct = default);
    Task<SecurityMetadataDto> InvestigateAsync(Guid adminId, Guid questionId, CancellationToken ct = default);
    Task<PlatformStatsDto> GetStatsAsync(CancellationToken ct = default);
    Task<List<AdminUserDto>> GetUsersAsync(string? search, CancellationToken ct = default);
    Task DeleteUserAsync(Guid adminId, Guid userId, CancellationToken ct = default);
    Task<List<BlockedIpDto>> GetBlockedIpsAsync(CancellationToken ct = default);
    Task BlockIpAsync(Guid adminId, BlockIpRequest request, CancellationToken ct = default);
    Task UnblockIpAsync(Guid adminId, Guid blockedIpId, CancellationToken ct = default);
}
