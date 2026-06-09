using CodeTracker.Application.Auth;
using CodeTracker.Application.Sessions;
using CodeTracker.Application.Stats;
using CodeTracker.Application.Tags;
using Microsoft.Extensions.DependencyInjection;

namespace CodeTracker.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ISessionService, SessionService>();
        services.AddScoped<ITagService, TagService>();
        services.AddScoped<IStatsService, StatsService>();
        return services;
    }
}
