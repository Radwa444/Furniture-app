using Furniture_app.ViewModels;

namespace Furniture_app.Views.nav;

public partial class HomePage : ContentPage
{
	public HomePage( HomeViewModel vm)
	{
		InitializeComponent();
		NavigationPage.SetHasNavigationBar(this, false);
		NavigationPage.SetHasBackButton(this, false);
		BindingContext = vm;
    }
}