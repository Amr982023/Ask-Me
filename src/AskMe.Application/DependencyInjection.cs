using AskMe.Application.Interfaces.Services;
using AskMe.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace AskMe.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<AuthService>();
        services.AddScoped<IAuthService>(sp => sp.GetRequiredService<AuthService>());
        services.AddScoped<UserService>();
        services.AddScoped<IUserService>(sp => sp.GetRequiredService<UserService>());
        services.AddScoped<QuestionService>();
        services.AddScoped<IQuestionService>(sp => sp.GetRequiredService<QuestionService>());
        services.AddScoped<VoteService>();
        services.AddScoped<IVoteService>(sp => sp.GetRequiredService<VoteService>());
        services.AddScoped<AdminService>();
        services.AddScoped<IAdminService>(sp => sp.GetRequiredService<AdminService>());
        return services;
    }
}
