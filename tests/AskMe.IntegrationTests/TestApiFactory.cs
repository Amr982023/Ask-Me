using AskMe.API.Controllers;
using AskMe.Application.Interfaces;
using AskMe.Infrastructure.Persistence;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace AskMe.IntegrationTests;

// A public type in the API assembly identifies its entry point; no production visibility change is needed.
internal sealed class TestApiFactory(string connectionString) : WebApplicationFactory<AuthController>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:DefaultConnection", connectionString);
        builder.UseSetting("Jwt:Secret", Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(48)));
        builder.UseSetting("Jwt:Issuer", "askme-integration");
        builder.UseSetting("Jwt:Audience", "askme-integration");
        builder.UseSetting("AllowedFrontendOrigin", "https://frontend.example.test");

        builder.ConfigureTestServices(services =>
        {
            // Force the test DB before Program's startup migration can resolve a context.
            // Even a production connection injected by local config cannot reach it.
            services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
            services.AddScoped(_ => new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseNpgsql(connectionString).Options);
            services.AddDataProtection().UseEphemeralDataProtectionProvider();
            services.RemoveAll<IEmailSender>();
            services.AddSingleton<IEmailSender, NoExternalEmail>();
            services.RemoveAll<IGoogleTokenValidator>();
            services.AddSingleton<IGoogleTokenValidator, NoExternalGoogle>();
            services.RemoveAll<IFacebookTokenValidator>();
            services.AddSingleton<IFacebookTokenValidator, NoExternalFacebook>();
        });
    }

    private sealed class NoExternalEmail : IEmailSender
    {
        public Task SendAsync(string toEmail, string subject, string htmlBody, CancellationToken cancellationToken = default)
            => throw new InvalidOperationException("External email is forbidden in integration tests.");
    }

    private sealed class NoExternalGoogle : IGoogleTokenValidator
    {
        public Task<AskMe.Application.DTOs.Response.ExternalUserInfo?> ValidateAsync(string idToken, CancellationToken cancellationToken = default)
            => throw new InvalidOperationException("External Google auth is forbidden in integration tests.");
    }

    private sealed class NoExternalFacebook : IFacebookTokenValidator
    {
        public Task<AskMe.Application.DTOs.Response.ExternalUserInfo?> ValidateAsync(string accessToken, CancellationToken cancellationToken = default)
            => throw new InvalidOperationException("External Facebook auth is forbidden in integration tests.");
    }
}
