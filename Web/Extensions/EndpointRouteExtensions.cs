namespace Food_Cycling.Web.Extensions;

public static class EndpointRouteExtensions
{
    public static ControllerActionEndpointConventionBuilder MapPresentationRoutes(this IEndpointRouteBuilder endpoints)
    {
        return endpoints.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}");
    }
}
