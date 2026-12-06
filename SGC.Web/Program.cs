using Microsoft.AspNetCore.Server.Kestrel.Core;
using SGC.Web.Components;
using SGC.Web.Services;

namespace SGC.Web;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Escuchar en el puerto que defina la plataforma (Render/Railway) o 8080 por defecto.
        var port = int.TryParse(Environment.GetEnvironmentVariable("PORT"), out var parsedPort) ? parsedPort : 8080;
        builder.WebHost.ConfigureKestrel(options =>
        {
            options.ListenAnyIP(port);
        });

        builder.Services.AddRazorComponents()
            .AddInteractiveServerComponents();
        builder.Services.AddSingleton<DatabaseService>();
        builder.Services.AddScoped<AppState>();

        var app = builder.Build();

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error");
            app.UseHsts();
        }

        // HTTPS lo termina el proxy de la plataforma; solo redirigir en desarrollo.
        if (app.Environment.IsDevelopment())
            app.UseHttpsRedirection();

        app.UseStaticFiles();
        app.UseAntiforgery();

        app.MapRazorComponents<App>()
            .AddInteractiveServerRenderMode();

        app.Run();
    }
}