using AskMe.Application.Services.Implementations;
using AskMe.Application.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace AskMe.Application;

public static class DependencyInjection
{
    // Application-layer use-case services (no MediatR - kept simple and
    // explicit for an MVP-scale codebase).
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IQuestionService, QuestionService>();
        services.AddScoped<IVoteService, VoteService>();
        services.AddScoped<IAdminService, AdminService>();
        return services;
    }
}
