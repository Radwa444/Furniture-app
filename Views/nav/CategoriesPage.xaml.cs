using Furniture_app.ViewModels;

namespace Furniture_app.Views.nav;

public partial class CategoriesPage : ContentPage
{
	public CategoriesPage(CategoryViewModel vm )
	{
		InitializeComponent();
		BindingContext = vm;
	}
}