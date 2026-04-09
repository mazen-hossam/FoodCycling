using Food_Cycling.Application.Common.Mappings;

namespace Food_Cycling.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddProjectMappings(configuration);

        return services;
    }
}
