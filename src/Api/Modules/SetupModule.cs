using System.Reflection;
using Api.Filters;
using Api.Settings;
using FluentValidation;

namespace Api.Modules;

public static class SetupModule
{
    public static IServiceCollection AddApiServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<ApplicationSettings>(
            configuration.GetSection(ApplicationSettings.SectionName));

        var settings = configuration
            .GetSection(ApplicationSettings.SectionName)
            .Get<ApplicationSettings>() ?? new ApplicationSettings();

        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        services.AddControllers(options =>
        {
            options.Filters.Add<ValidationExceptionFilter>();
            options.Filters.Add<ValidationActionFilter>();
        });

        services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
            {
                if (settings.AllowedOrigins.Length == 0 || settings.AllowedOrigins.Contains("*"))
                {
                    policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
                }
                else
                {
                    policy.WithOrigins(settings.AllowedOrigins).AllowAnyHeader().AllowAnyMethod();
                }
            });
        });

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();

        return services;
    }
}