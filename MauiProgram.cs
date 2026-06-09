using Microsoft.Extensions.Logging;
using vote_and_scout.Services;
using vote_and_scout.ViewModels;
using vote_and_scout.Views;

namespace vote_and_scout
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

            //Service registration
            builder.Services.AddSingleton<MockDataService>();

            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<RegisterViewModel>();
            builder.Services.AddTransient<RegisterPage>();

            builder.Services.AddTransient<SwipeViewModel>();
            builder.Services.AddTransient<SwipePage>();

            builder.Services.AddTransient<ScoutPoolViewModel>();
            builder.Services.AddTransient<ScoutPoolPage>();
            builder.Services.AddTransient<RequestDetailsViewModel>();
            builder.Services.AddTransient<RequestDetailsPage>();
            builder.Services.AddTransient<VoteViewModel>();
            builder.Services.AddTransient<VotePage>();
            builder.Services.AddTransient<AnalysisViewModel>();
            builder.Services.AddTransient<AnalysisPage>();
            builder.Services.AddTransient<ErrorPage>();
            builder.Services.AddTransient<SuccessPage>();
            builder.Services.AddTransient<DealConfirmedViewModel>();
            builder.Services.AddTransient<DealConfirmedPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif


            return builder.Build();
        }
    }
}
