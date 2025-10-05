using System;
using Microsoft.Maui.Controls;

namespace Furniture_app.Views.Onboarding
{
    public partial class OnboardingPage3 : ContentPage
    {
        public OnboardingPage3()
        {
            InitializeComponent();
        }

        private async void OnImageButtonClick(object sender, EventArgs e)
        {
            Preferences.Set("HasSeenOnboarding", true);
            await Shell.Current.GoToAsync("//login");
        }
    }
}