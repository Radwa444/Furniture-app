using Furniture_app.ViewModels;

namespace Furniture_app.Views.auth;

public partial class LoginPage : ContentPage
{
	public LoginPage(AuthViewModel vm )
	{
		InitializeComponent();
		NavigationPage.SetHasNavigationBar(this, false);
		NavigationPage.SetHasBackButton(this, false);
		BindingContext = vm;
    }
	
	
}