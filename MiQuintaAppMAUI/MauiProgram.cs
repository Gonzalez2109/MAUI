using Microsoft.Extensions.Logging;
using System.IO;

namespace MiQuintaAppMAUI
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

            // REGISTRO DE SQLITE (Paso 4 de tu guía)
            builder.Services.AddSingleton<DatabaseService>(provider =>
            {
                string dbPath = Path.Combine(FileSystem.AppDataDirectory, "contacts.db3");
                return new DatabaseService(dbPath);
            });

            // Registrar la página y su ViewModel
            builder.Services.AddTransient<ContactsViewModel>();
            builder.Services.AddTransient<MainPage>();

            return builder.Build();
        }
    }
}
