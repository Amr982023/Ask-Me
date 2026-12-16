using AskMe.Domain.Projections;
using AskMe.Application.DTOs.Response;
using AskMe.Application.DTOs.Request;
using AskMe.Application.Exceptions;
using AskMe.Application.Interfaces;
using AskMe.Application.Interfaces.Services;
using AskMe.Domain.Entities;
using AskMe.Domain.Enums;
using AskMe.Domain.Interfaces;

namespace AskMe.Application.Services;

// Every method here assumes the caller has already been verified as Admin at
// the API layer (via [Authorize(Roles = "Admin")]) - this service additionally
// writes an audit entry for every sensitive action or view, per requirement.
public class AdminService : IAdminService
{
    private readonly IUnitOfWork _unitOfWork;

    public AdminService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<PagedResult<AdminQuestionDto>> GetAllQuestionsAsync(int page, int pageSize, CancellationToken ct = default)
    {
        page = page < 1 ? 1 : page;
        pageSize = pageSize is < 1 or > 100 ? 20 : pageSize;

        var result = await _unitOfWork.Questions.ReadAdminPageAsync(page, pageSize, ct);
        var items = result.Items.Select(q => new AdminQuestionDto(q.Id, q.TargetUsername, q.Content,
            q.IsAnonymous, q.IsVisible, q.IsDeleted, q.VoteCount, q.CreatedAt)).ToList();
        return new PagedResult<AdminQuestionDto> { Items = items, Page = page, PageSize = pageSize, TotalCount = result.TotalCount };
    }

    public async Task SetVisibilityAsync(Guid adminId, Guid questionId, bool isVisible, CancellationToken ct = default)
    {
        var q = await _unitOfWork.Questions.GetByIdAsync(questionId, ct)
            ?? throw new NotFoundException("Question", questionId);

        q.IsVisible = isVisible;
        _unitOfWork.SecurityAuditLogs.Add(new SecurityAuditLog
        {
            AdminUserId = adminId,
            QuestionId = questionId,
            Action = isVisible ? SecurityAction.UnhideQuestion : SecurityAction.HideQuestion,
        });
        await _unitOfWork.CommitAsync(ct);
    }

    public async Task DeleteAsync(Guid adminId, Guid questionId, CancellationToken ct = default)
    {
        var q = await _unitOfWork.Questions.GetByIdAsync(questionId, ct)
            ?? throw new NotFoundException("Question", questionId);

        q.MarkDeleted();
        _unitOfWork.SecurityAuditLogs.Add(new SecurityAuditLog
        {
            AdminUserId = adminId,
            QuestionId = questionId,
            Action = SecurityAction.DeleteQuestion,
        });
        await _unitOfWork.CommitAsync(ct);
    }

    /// The one place in the whole system that returns SourceIp/UserAgent -
    /// never reachable from public or profile-owner endpoints. Recording the
    /// audit entry is committed before the metadata is returned.
    public async Task<SecurityMetadataDto> InvestigateAsync(Guid adminId, Guid questionId, CancellationToken ct = default)
    {
        var metadata = await _unitOfWork.QuestionSecurityMetadata.ReadByQuestionIdAsync(questionId, ct)
            ?? throw new NotFoundException("QuestionSecurityMetadata", questionId);

        _unitOfWork.SecurityAuditLogs.Add(new SecurityAuditLog
        {
            AdminUserId = adminId,
            QuestionId = questionId,
            Action = SecurityAction.ViewSecurityMetadata,
        });
        await _unitOfWork.CommitAsync(ct);

        return new SecurityMetadataDto(
            metadata.QuestionId, metadata.SourceIp, metadata.UserAgent,
            metadata.AuthenticatedUserId, metadata.SubmittedAt);
    }

    public async Task<PlatformStatsDto> GetStatsAsync(CancellationToken ct = default)
    {
        var since = DateTime.UtcNow.AddDays(-7);
        return new PlatformStatsDto(
            await _unitOfWork.Users.CountAsync(ct),
            await _unitOfWork.Questions.CountNotDeletedAsync(ct),
            await _unitOfWork.Answers.CountAsync(ct),
            await _unitOfWork.Questions.CountHiddenNotDeletedAsync(ct),
            await _unitOfWork.Questions.CountRecentNotDeletedAsync(since, ct));
    }

    // ---------------- User management ----------------

    public async Task<List<AdminUserDto>> GetUsersAsync(string? search, CancellationToken ct = default)
    {
        var users = await _unitOfWork.Users.ReadAdminListAsync(search, ct);
        var userIds = users.Select(u => u.Id).ToList();
        var countsByUser = await _unitOfWork.Questions.CountByTargetUserAsync(userIds, ct);

        return users.Select(u => new AdminUserDto(
            u.Id, u.Username, u.DisplayName, u.Email, u.Role.ToString(),
            countsByUser.GetValueOrDefault(u.Id, 0), u.CreatedAt, u.RegistrationIp
        )).ToList();
    }

    /// Deletes a user account. Questions SENT TO them cascade-delete (with
    /// their answers/votes/security metadata/follow-ups) via the FK
    /// configuration; questions THEY asked other people are kept, with the
    /// author link set to null (SetNull), same as any other account deletion.
    public async Task DeleteUserAsync(Guid adminId, Guid userId, CancellationToken ct = default)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId, ct)
            ?? throw new NotFoundException("User", userId);

        if (user.IsAdmin)
            throw new ValidationException("Admin accounts can't be deleted from this panel.");

        _unitOfWork.Users.Remove(user);
        _unitOfWork.SecurityAuditLogs.Add(new SecurityAuditLog
        {
            AdminUserId = adminId,
            Action = SecurityAction.DeleteUser,
            Notes = $"Deleted user '{user.Username}' ({user.Id})",
        });
        await _unitOfWork.CommitAsync(ct);
    }

    // ---------------- IP blocking ----------------

    public async Task<List<BlockedIpDto>> GetBlockedIpsAsync(CancellationToken ct = default)
    {
        var blocked = await _unitOfWork.BlockedIps.ReadAllNewestFirstAsync(ct);
        return blocked.Select(b => new BlockedIpDto(b.Id, b.IpAddress, b.Reason, b.CreatedAt)).ToList();
    }

    public async Task BlockIpAsync(Guid adminId, BlockIpRequest request, CancellationToken ct = default)
    {
        var ip = request.IpAddress.Trim();
        if (string.IsNullOrEmpty(ip))
            throw new ValidationException("An IP address is required.");

        var alreadyBlocked = await _unitOfWork.BlockedIps.ExistsAsync(ip, ct);
        if (alreadyBlocked) return;

        _unitOfWork.BlockedIps.Add(new BlockedIp { IpAddress = ip, Reason = request.Reason, BlockedByAdminId = adminId });
        _unitOfWork.SecurityAuditLogs.Add(new SecurityAuditLog
        {
            AdminUserId = adminId,
            Action = SecurityAction.BlockIp,
            Notes = $"Blocked IP {ip}",
        });
        await _unitOfWork.CommitAsync(ct);
    }

    public async Task UnblockIpAsync(Guid adminId, Guid blockedIpId, CancellationToken ct = default)
    {
        var entry = await _unitOfWork.BlockedIps.GetByIdAsync(blockedIpId, ct)
            ?? throw new NotFoundException("BlockedIp", blockedIpId);

        _unitOfWork.BlockedIps.Remove(entry);
        _unitOfWork.SecurityAuditLogs.Add(new SecurityAuditLog
        {
            AdminUserId = adminId,
            Action = SecurityAction.UnblockIp,
            Notes = $"Unblocked IP {entry.IpAddress}",
        });
        await _unitOfWork.CommitAsync(ct);
    }
}
