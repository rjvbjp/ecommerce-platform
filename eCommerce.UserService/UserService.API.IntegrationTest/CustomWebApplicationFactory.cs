using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using UserService.Core.ServiceContracts;

namespace UserService.API.IntegrationTest;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly IUsersService _usersService;

    public CustomWebApplicationFactory(IUsersService usersService)
    {
        _usersService = usersService;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IUsersService>();

            services.AddSingleton(_usersService);
        });
    }
}
