using AskMe.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;

namespace AskMe.Infrastructure.Services;

internal sealed class ConfiguredFrontendOrigin(IConfiguration configuration) : IFrontendOrigin
{
    public string GetOrigin() => configuration["AllowedFrontendOrigin"] ?? string.Empty;
}
