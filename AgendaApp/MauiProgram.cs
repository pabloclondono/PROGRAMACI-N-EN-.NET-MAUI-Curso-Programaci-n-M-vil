using Microsoft.Extensions.Logging;
using AgendaApp.Services;
using AgendaApp.ViewModels;
using AgendaApp.Pages;

namespace AgendaApp;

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

        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "contacts.db3");
        var databaseService = new DatabaseService(dbPath);
        _ = databaseService.SeedDataAsync();
        builder.Services.AddSingleton(databaseService);
        builder.Services.AddSingleton<ContactsViewModel>();
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<ContactPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
