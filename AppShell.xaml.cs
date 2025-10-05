
using Furniture_app.Utilities;
using Furniture_app.Views.auth;
using Furniture_app.Views.nav;
using Furniture_app.Views.Onboarding;

namespace Furniture_app
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            RegisterRoutes();
            NavAfterSplash();
        }

        private static async void NavAfterSplash()
        {
            await Task.Delay(200);

           // await Shell.Current.GoToAsync("//onboarding1");

            var hasSeenOnboarding = Preferences.Get("HasSeenOnboarding", false);
           
            if (!hasSeenOnboarding) await Shell.Current.GoToAsync("//onboarding1");
            else
            {
                await Shell.Current.
                    GoToAsync(Constants.HomePageRoute);
            }

        }

        private void RegisterRoutes()
        {
            Routing.RegisterRoute("onboarding2", typeof(OnboardingPage2));
            Routing.RegisterRoute("onboarding3", typeof(OnboardingPage3));
            Routing.RegisterRoute("login", typeof(LoginPage));
           Routing.RegisterRoute("home",typeof(HomePage));
            Routing.RegisterRoute("category", typeof(CategoriesPage));

        }
    }
}
