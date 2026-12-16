using AskMe.Application.DTOs.Request;
using AskMe.Application.Exceptions;
using AskMe.Application.Services;
using AskMe.Domain.Entities;
using AskMe.Domain.Enums;
using NSubstitute;

namespace AskMe.UnitTests;

public class AuthAndAdminTests
{
    private readonly TestDoubles _d = new();

    [Fact]
    public async Task Registration_creates_pending_record_and_commits_before_sending_OTP()
    {
        var steps = new List<string>();
        _d.Passwords.Hash("test-password").Returns("password-hash");
        _d.OtpHasher.Hash(Arg.Any<string>()).Returns("otp-hash");
        _d.Pending.When(r => r.Add(Arg.Any<PendingRegistration>())).Do(call =>
        {
            var pending = call.Arg<PendingRegistration>();
            Assert.Equal("sample@example.test", pending.Email);
            Assert.Equal("example_user", pending.Username);
            Assert.Equal("otp-hash", pending.CodeHash);
            steps.Add("pending");
        });
        _d.Work.CommitAsync(default).Returns(_ => { steps.Add("commit"); return Task.CompletedTask; });
        _d.Email.SendAsync("sample@example.test", Arg.Any<string>(), Arg.Any<string>(), default)
            .Returns(_ => { steps.Add("email"); return Task.CompletedTask; });

        await _d.AuthService().RegisterAsync(new(" EXAMPLE_USER ", " SAMPLE@EXAMPLE.TEST ", "test-password", "Example"));

        Assert.Equal(new[] { "pending", "commit", "email" }, steps);
        _d.Users.DidNotReceive().Add(Arg.Any<User>());
    }

    [Fact]
    public async Task Verification_commits_new_user_and_pending_deletion_before_issuing_token()
    {
        var pending = new PendingRegistration
        {
            Username = "example", Email = "sample@example.test", DisplayName = "Example",
            PasswordHash = "existing-hash", CodeHash = "otp-hash", ExpiresAt = DateTime.UtcNow.AddMinutes(1),
        };
        var steps = new List<string>();
        _d.Pending.FindByEmailAsync(pending.Email, default).Returns(pending);
        _d.OtpHasher.Verify("123456", pending.CodeHash).Returns(true);
        _d.Users.When(r => r.Add(Arg.Any<User>())).Do(call =>
        {
            var user = call.Arg<User>();
            Assert.Equal(pending.Email, user.Email);
            Assert.Equal(pending.PasswordHash, user.PasswordHash);
            Assert.True(user.EmailConfirmed);
            steps.Add("add-user");
        });
        _d.Pending.When(r => r.Remove(pending)).Do(_ => steps.Add("remove-pending"));
        _d.Work.CommitAsync(default).Returns(_ => { steps.Add("commit"); return Task.CompletedTask; });
        _d.Tokens.GenerateToken(Arg.Any<User>()).Returns(_ =>
        {
            steps.Add("token");
            return ("test-token", DateTime.UtcNow.AddHours(1));
        });

        var result = await _d.AuthService().VerifyEmailAsync(new(pending.Email, "123456"));

        Assert.Equal("test-token", result.Token);
        Assert.Equal(new[] { "add-user", "remove-pending", "commit", "token" }, steps);
        await _d.Work.Received(1).CommitAsync(default);
    }

    [Theory]
    [InlineData(OtpPurpose.PasswordReset)]
    [InlineData(OtpPurpose.PasswordChange)]
    public async Task Otp_consumption_is_committed_before_password_update(OtpPurpose purpose)
    {
        var user = new User { Username = "example", Email = "sample@example.test", PasswordHash = "old-hash" };
        var otp = new OtpCode { UserId = user.Id, Purpose = purpose, CodeHash = "otp-hash", ExpiresAt = DateTime.UtcNow.AddMinutes(1) };
        _d.Users.FindByEmailAsync(user.Email, default).Returns(user);
        _d.Users.GetByIdAsync(user.Id, default).Returns(user);
        _d.OtpCodes.FindActiveCandidatesAsync(user.Id, purpose, default).Returns(new[] { otp });
        _d.OtpHasher.Verify("123456", "otp-hash").Returns(true);
        _d.Passwords.Verify("old-password", "old-hash").Returns(true);
        _d.Passwords.Hash("new-password").Returns("new-hash");
        var saves = new List<(bool OtpConsumed, string? PasswordHash)>();
        _d.Work.CommitAsync(default).Returns(_ =>
        {
            saves.Add((otp.ConsumedAt.HasValue, user.PasswordHash));
            return Task.CompletedTask;
        });
        var service = _d.AuthService();

        if (purpose == OtpPurpose.PasswordReset)
            await service.ResetPasswordAsync(new(user.Email, "123456", "new-password"));
        else
            await service.ChangePasswordAsync(user.Id, new("old-password", "new-password", "123456"));

        Assert.Equal(new (bool, string?)[] { (true, "old-hash"), (true, "new-hash") }, saves);
    }

    [Fact]
    public async Task Admin_cannot_delete_an_admin_account_and_no_audit_or_save_occurs()
    {
        var account = new User { Username = "admin", Email = "admin@example.test", Role = UserRole.Admin };
        _d.Users.GetByIdAsync(account.Id, default).Returns(account);

        await Assert.ThrowsAsync<ValidationException>(() => new AdminService(_d.Work).DeleteUserAsync(Guid.NewGuid(), account.Id));
        _d.Users.DidNotReceive().Remove(account);
        _d.Audits.DidNotReceive().Add(Arg.Any<SecurityAuditLog>());
        await _d.Work.DidNotReceive().CommitAsync(default);
    }

    [Fact]
    public async Task Admin_visibility_change_stages_audit_and_commits_once()
    {
        var admin = Guid.NewGuid();
        var question = new Question { TargetUserId = Guid.NewGuid(), Content = "text" };
        _d.Questions.GetByIdAsync(question.Id, default).Returns(question);
        _d.Work.CommitAsync(default).Returns(_ =>
        {
            Assert.False(question.IsVisible);
            _d.Audits.Received(1).Add(Arg.Is<SecurityAuditLog>(log => log.AdminUserId == admin
                && log.QuestionId == question.Id && log.Action == SecurityAction.HideQuestion));
            return Task.CompletedTask;
        });

        await new AdminService(_d.Work).SetVisibilityAsync(admin, question.Id, false);
        await _d.Work.Received(1).CommitAsync(default);
    }
}
