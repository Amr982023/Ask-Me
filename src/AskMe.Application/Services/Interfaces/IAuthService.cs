using AskMe.Application.Auth;

namespace AskMe.Application.Services.Interfaces;

public interface IAuthService
{
    Task<RegisterResultDto> RegisterAsync(RegisterRequest request, CancellationToken ct = default);
    Task<AuthResultDto> VerifyEmailAsync(VerifyEmailRequest request, CancellationToken ct = default);
    Task ResendVerificationAsync(ResendVerificationRequest request, CancellationToken ct = default);
    Task<AuthResultDto> LoginAsync(LoginRequest request, CancellationToken ct = default);
    Task ForgotPasswordAsync(ForgotPasswordRequest request, CancellationToken ct = default);
    Task ResetPasswordAsync(ResetPasswordRequest request, CancellationToken ct = default);
    Task<AuthResultDto> GoogleLoginAsync(GoogleLoginRequest request, CancellationToken ct = default);
    Task<AuthResultDto> FacebookLoginAsync(FacebookLoginRequest request, CancellationToken ct = default);
    Task RequestPasswordChangeOtpAsync(Guid userId, CancellationToken ct = default);
    Task ChangePasswordAsync(Guid userId, ChangePasswordRequest request, CancellationToken ct = default);
}
