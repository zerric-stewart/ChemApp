using Microsoft.Extensions.Logging;
using System.IO;

namespace ChemApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif
            // Register database service
            builder.Services.AddSingleton<ChemicalLogDatabase>(s =>
            {
                string dbPath = Path.Combine(FileSystem.AppDataDirectory, "chemical_logs.db3");
                return new ChemicalLogDatabase(dbPath);
            });

            builder.Services.AddSingleton<RouteDatabase>(s =>
            {
                string dbPath = Path.Combine(FileSystem.AppDataDirectory, "routes.db3");
                return new RouteDatabase(dbPath);
            });

            // Register shared services
            builder.Services.AddSingleton<CustomerDirectory>();
            builder.Services.AddSingleton<SupabaseService>();

            // Register pages with dependency injection
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddSingleton<HomePage>();
            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddSingleton<CustomersPage>();
            builder.Services.AddTransient<LogViewerPage>(s =>
                new LogViewerPage(
                    s.GetRequiredService<ChemicalLogDatabase>(),
                    s.GetRequiredService<CustomerDirectory>(),
                    s.GetRequiredService<SupabaseService>()));
            builder.Services.AddTransient<EditLogPage>();
            builder.Services.AddTransient<SaltSystemPage>();
            builder.Services.AddTransient<EditCustomerPage>();
            builder.Services.AddSingleton<RoutesPage>();
            builder.Services.AddTransient<RouteDetailPage>();
            builder.Services.AddTransient<RouteStopDetailPage>();
            builder.Services.AddTransient<RouteChlorineLogPage>();
            builder.Services.AddTransient<RouteSaltLogPage>();
            builder.Services.AddTransient<EditRoutePage>();
            builder.Services.AddTransient<RouteHistoryPage>();


            return builder.Build();
        }
    }
}
