namespace Food_Cycling.Application.Common.Mappings;

public static class MappingRegistration
{
    public static IServiceCollection AddProjectMappings(this IServiceCollection services, IConfiguration configuration)
    {
        // Register AutoMapper profiles here once the package is installed.
        // Example:
        // services.AddAutoMapper(typeof(SomeMappingProfile).Assembly);

        return services;
    }
}
