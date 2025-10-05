using CommunityToolkit.Maui;
using Furniture_app.Servies.concrete;
using Furniture_app.Servies.interfaces;
using Furniture_app.Utilities;
using Furniture_app.Utilities.NewFolder;
using Furniture_app.ViewModels;
using Microsoft.Extensions.Logging;




namespace Furniture_app
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()


                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("Montserrat-Bold.ttf", "MontserratBold");
                    fonts.AddFont("Montserrat-Regular.ttf", "MontserratRegular");
                    fonts.AddFont("Montserrat-SemiBold.ttf", "MontserratSemiBold");
                    fonts.AddFont("fa-solid-900", "FontAwesomeSolid");
                    fonts.AddFont("MauiMaterialAssets.ttf", "MaterialAssets");
                    fonts.AddFont("Montserrat-Medium.ttf", "MontserratMedium");

                })
                .RegisterAppServices()
                .RegisterViewModels()
                .RegisterViews()
                .RegisterModels();

#if DEBUG
            builder.Logging.AddDebug();
#endif
            
            return builder.Build();
        }


      private static MauiAppBuilder RegisterAppServices(this MauiAppBuilder mauiAppBuilder)
        {
            mauiAppBuilder.Services.AddSingleton<AppShell>();
            mauiAppBuilder.Services.AddHttpClient("FurnitureApiClient", client =>
            {
                client.BaseAddress = new Uri(Constants.BaseUrl);
                client.Timeout = TimeSpan.FromSeconds(30);
                client.DefaultRequestHeaders.Add("Accept", "application/json");
            });
            mauiAppBuilder.Services.AddLogging();
            //mauiAppBuilder.Services.AddScoped<IBaseApiService, BaseApiService>();
            mauiAppBuilder.Services.AddScoped<IAuthService, AuthService>();
            mauiAppBuilder.Services.AddScoped<ICategories, CategoryService>();
            mauiAppBuilder.Services.AddScoped<IProducts, ProductService>();
            mauiAppBuilder.Services.AddSingleton<TruncateConverter>();





            return mauiAppBuilder;
        }
        private static MauiAppBuilder RegisterViewModels(this MauiAppBuilder mauiAppBuilder)
            
        {
            mauiAppBuilder.Services.AddTransient<AuthViewModel>();
            mauiAppBuilder.Services.AddTransient<HomeViewModel>();
            mauiAppBuilder.Services.AddTransient<CategoryViewModel>();
            return mauiAppBuilder;
        }
        private static MauiAppBuilder RegisterViews(this MauiAppBuilder mauiAppBuilder)
        {
            mauiAppBuilder.Services.AddTransient<Views.auth.LoginPage>();
            mauiAppBuilder.Services.AddTransient<Views.nav.CategoriesPage>();
            mauiAppBuilder.Services.AddTransient<Views.nav.HomePage>();
            return mauiAppBuilder;
        }

        private static MauiAppBuilder RegisterModels(this MauiAppBuilder mauiAppBuilder )
        {
            return mauiAppBuilder;
        }

    }

    
   
}
