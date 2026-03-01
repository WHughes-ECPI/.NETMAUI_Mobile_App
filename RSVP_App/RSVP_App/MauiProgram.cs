using RSVP_App.Services.API;
using Microsoft.Extensions.Logging;

namespace RSVP_App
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
            builder.Services.AddSingleton(sp =>
            {
                var http = new HttpClient
                {
                    BaseAddress = new Uri(ApiConfig.BaseUrl)
                };
                return new AuthApiClient(http);
            });

            return builder.Build();
        }
    }
}
