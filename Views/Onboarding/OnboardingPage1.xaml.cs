using Microsoft.Maui.Controls;

namespace Furniture_app.Views.Onboarding
{
    public partial class OnboardingPage1 : ContentPage
    {
        public OnboardingPage1()
        {
            InitializeComponent();
        }

        private async void OnImageButtonClicked(object sender, EventArgs e)
        {

            await Shell.Current.GoToAsync("onboarding2");
        }
    }
}