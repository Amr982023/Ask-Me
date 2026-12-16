namespace AskMe.Application.DTOs.Response;

// Registration no longer returns a token directly - the account can't log in
// until the emailed code is verified.
public record RegisterResultDto(string Email, string Message);

public record AuthResultDto(string Token, DateTime ExpiresAtUtc, Guid UserId, string Username, string Role);
