using AskMe.Application.Interfaces;
using AskMe.Application.Services;
using AskMe.Domain.Entities;
using AskMe.Domain.Interfaces;
using AskMe.Domain.Interfaces.Repositories;
using NSubstitute;

namespace AskMe.UnitTests;

internal sealed class TestDoubles
{
    public IUserRepository Users { get; } = Substitute.For<IUserRepository>();
    public IQuestionRepository Questions { get; } = Substitute.For<IQuestionRepository>();
    public IQuestionVoteRepository Votes { get; } = Substitute.For<IQuestionVoteRepository>();
    public IQuestionSecurityMetadataRepository Metadata { get; } = Substitute.For<IQuestionSecurityMetadataRepository>();
    public IGenericRepository<SecurityAuditLog> Audits { get; } = Substitute.For<IGenericRepository<SecurityAuditLog>>();
    public IOtpCodeRepository OtpCodes { get; } = Substitute.For<IOtpCodeRepository>();
    public IPendingRegistrationRepository Pending { get; } = Substitute.For<IPendingRegistrationRepository>();
    public IBlockedIpRepository BlockedIps { get; } = Substitute.For<IBlockedIpRepository>();
    public IUnitOfWork Work { get; } = Substitute.For<IUnitOfWork>();
    public IRequestContextService Request { get; } = Substitute.For<IRequestContextService>();
    public IPasswordHasher Passwords { get; } = Substitute.For<IPasswordHasher>();
    public IOtpHasher OtpHasher { get; } = Substitute.For<IOtpHasher>();
    public IEmailSender Email { get; } = Substitute.For<IEmailSender>();
    public ITokenService Tokens { get; } = Substitute.For<ITokenService>();
    public const string Ip = "192.0.2.21";

    public TestDoubles()
    {
        Work.Users.Returns(Users);
        Work.Questions.Returns(Questions);
        Work.QuestionVotes.Returns(Votes);
        Work.QuestionSecurityMetadata.Returns(Metadata);
        Work.SecurityAuditLogs.Returns(Audits);
        Work.OtpCodes.Returns(OtpCodes);
        Work.PendingRegistrations.Returns(Pending);
        Work.BlockedIps.Returns(BlockedIps);
        Request.IpAddress.Returns(Ip);
    }

    public QuestionService QuestionsService() => new(Work, Request,
        Substitute.For<IFileStorageService>(), Substitute.For<IFrontendOrigin>());

    public AuthService AuthService() => new(Work, Passwords, OtpHasher, Tokens, Email,
        Substitute.For<IGoogleTokenValidator>(), Substitute.For<IFacebookTokenValidator>(), Request);
}
