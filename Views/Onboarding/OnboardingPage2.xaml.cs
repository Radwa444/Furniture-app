using Microsoft.Maui.Controls;

namespace Furniture_app.Views.Onboarding;

public partial class OnboardingPage2 : ContentPage
{
	public OnboardingPage2()
	{
		InitializeComponent();
        NavigationPage.SetHasNavigationBar(this, false);
        NavigationPage.SetHasBackButton(this, false);
    }
    private async void OnImageButtonClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("onboarding3");
    }
}