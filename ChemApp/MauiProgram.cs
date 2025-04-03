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
            builder.Services.AddSingleton<ChemicalLogDatabase>(s =>
            {
                string dbPath = Path.Combine(FileSystem.AppDataDirectory, "chemical_logs.db3");
                return new ChemicalLogDatabase(dbPath);
            });

            return builder.Build();
        }
    }
}
