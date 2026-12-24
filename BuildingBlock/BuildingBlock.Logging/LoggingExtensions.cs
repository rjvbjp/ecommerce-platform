using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Serilog;

namespace BuildingBlock.Logging;

public static class LoggingExtensions
{
    // Register and configure Serilog with Console and Seq sinks.
    public static IServiceCollection AddCustomLogging(this IServiceCollection services,IConfiguration configuration)
    {
        services.AddSerilog((serviceProvider,loggerConfiguration) => 
        {
        loggerConfiguration.ReadFrom.Configuration(configuration)
                           .ReadFrom.Services(serviceProvider)
                           .Enrich.FromLogContext(); 
        });

        return services;
    }
 // Register Serilog HTTP request logging middleware.
    public static IApplicationBuilder UseCustomRequestLogging(this IApplicationBuilder app)
    {
        app.UseSerilogRequestLogging();
        return app;
    }
    
}



