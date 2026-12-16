namespace AskMe.Application.DTOs.Request;

public record UpdateProfileRequest(
    string Username, string DisplayName, string? Bio, string? AboutMe,
    string? WebsiteUrl, string? TwitterUrl, string? FacebookUrl,
    string? GithubUrl, string? LinkedinUrl, string? YoutubeUrl, string? TiktokUrl
);
