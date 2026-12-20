using Microsoft.Extensions.DependencyInjection;
using UserService.Core.ServiceContracts;
using UserService.Core.Services;

namespace UserService.Core;

public static class DependencyInjection
{
    public static IServiceCollection AddCore(this IServiceCollection services)
    {
        services.AddTransient<IUsersService, UsersService>();
        services.AddScoped<ISecurityService, BCryptSecurityService>();
        return services;
    }
}
