using Food_Cycling.Application;
using Food_Cycling.Infrastructure;
using Food_Cycling.Web;
using Food_Cycling.Web.Extensions;

namespace Food_Cycling;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services
            .AddApplicationServices(builder.Configuration)
            .AddInfrastructureServices(builder.Configuration)
            .AddWebServices(builder.Configuration);

        var app = builder.Build();

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseRouting();
        app.UseAuthorization();

        app.MapStaticAssets();
        app.MapPresentationRoutes().WithStaticAssets();

        app.Run();
    }
}
