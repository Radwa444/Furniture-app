using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Furniture_app.Models.nav.home.Category;
using Furniture_app.Models.nav.home.Product;
using Furniture_app.Servies.interfaces;
using Furniture_app.Utilities;
using Furniture_app.Utilities.NewFolder;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Furniture_app.ViewModels
{
   public partial class HomeViewModel : BaseViewModel
    { private readonly ICategories _categories;
        private readonly IProducts _products;
        [ObservableProperty]
        private Category selectedCategory;
        [ObservableProperty]
        private Product selectProduct;
        public ObservableCollection<Category> Categories { get; } = new() ;
        public ObservableCollection<Product> Products { get; } = new();

       public HomeViewModel(IProducts products, ICategories categories)
        {
            _categories = categories;
            _products = products;
            _ = TaskAsync();
         
            
        }
        [RelayCommand]
       async Task GetProductAsync()
        {
            await LoadProducts();
        }

        [RelayCommand]
        async Task GetCategoryAsync()
        {
           await LoadCategories();
        }
        [RelayCommand]
        async Task GoToCategory()
        {
            try
            {
                await Shell.Current.GoToAsync(Constants.CatogeryPageRoute);
                await Shell.Current.DisplayAlert("Success", "Navigation completed", "OK");
            }
            catch (Exception e)
            {
                await Shell.Current.DisplayAlert("Error", e.Message, "OK");
            }

        }
        async Task TaskAsync()
        {
           
            try
            {
               
                await LoadCategories();
                await LoadProducts();

            }
            catch(Exception ex)
            {

                Debug.WriteLine($"Error: {ex.Message}");

            }
            finally
            {
                SetSuccessState();
            }

        }
       async partial void OnSelectedCategoryChanged(Category value)
        {

            if (value == null) return;
           
            isBusy = true;
            try
            {
               
                var products = await _products.GetAllProductsByCategory(value.Id);
              
                if (Products.Count!=0)Products.Clear();
              
               
                foreach (var item in products)Products.Add(item);
            }
            catch(Exception ex)
            {
                Debug.WriteLine($"Error: {ex.Message}");
                await Shell.Current.DisplayAlert("Error!", ex.Message, "OK");
            }
            finally
            {
                IsBusy = false;
            }


           
        }
         private async Task LoadCategories()
        {    
            if (IsBusy) {
                Debug.WriteLine($"Error: ");
                return;


            }

            IsBusy = true;
            try
            {
                var listCategory = await _categories.GetCategories();
                if (Categories.Count != 0) Categories.Clear();
                foreach (var category in listCategory)
                {

                    Categories.Add(category);
                }
                Debug.WriteLine($"count: {Categories.Count}");
            }
            catch (Exception ex)
            {

                //Debug.WriteLine($"Unable to get categories: {ex.Message}");
                Debug.WriteLine($"Error: {ex.Message}");
                await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
            }
            finally
            {
                IsBusy = false;
            }



        }
        async Task LoadProducts()
        {
            try
            {
                var products = await _products.GetProducts();

                if (Products.Count != 0) Products.Clear();

                foreach (var product in products) Products.Add(product);


            }
            catch (Exception e)
            {
                Debug.WriteLine($"Error: {e.Message}");
                await Shell.Current.DisplayAlert("Error!", e.Message, "OK");
            }
            finally
            {
                IsBusy = false;
            }

        }




    }

}
