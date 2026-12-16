using AskMe.Application.DTOs.Response;

namespace AskMe.Application.Interfaces;

public interface IGoogleTokenValidator
{
    /// Validates a Google Identity Services ID token. Returns null if invalid/expired.
    Task<ExternalUserInfo?> ValidateAsync(string idToken, CancellationToken cancellationToken = default);
}
