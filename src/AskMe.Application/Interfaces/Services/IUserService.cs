using AskMe.Application.DTOs.Request;
using AskMe.Application.DTOs.Response;

namespace AskMe.Application.Interfaces.Services;

public interface IUserService
{
    Task<PublicProfileDto> GetPublicProfileAsync(string username, CancellationToken ct = default);
    Task<MeDto> GetMeAsync(Guid userId, CancellationToken ct = default);
    Task UpdateProfileAsync(Guid userId, UpdateProfileRequest request, CancellationToken ct = default);
    Task<List<SearchResultDto>> SearchProfilesAsync(string query, CancellationToken ct = default);
    Task UpdateProfileImageAsync(Guid userId, Stream content, string fileName, string contentType, CancellationToken ct = default);
}
