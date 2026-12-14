using Microsoft.Extensions.Logging;
using PinteaRazvanLab7.Data;

namespace PinteaRazvanLab7
;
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
        builder.Services.AddSingleton(new HttpClient
        {
            BaseAddress = new Uri(Constants.BaseAddress)
        });
        builder.Services.AddSingleton<IShopListService, RestShopListService>();


#if DEBUG
        builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    
   }
