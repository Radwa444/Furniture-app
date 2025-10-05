using CommunityToolkit.Mvvm.Input;
using Furniture_app.Models.nav.home.Category;
using Furniture_app.Servies.interfaces;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Furniture_app.ViewModels
{
  public partial  class CategoryViewModel : BaseViewModel
    {
        private ICategories _categories;
       public ObservableCollection<Category> Categories { get; } = new();
       public CategoryViewModel(ICategories categories)
        {
            _categories = categories;
            _ = GetCategories();
        }

        [RelayCommand]
        async Task GetCategories()
        {
            if (IsBusy) return;
            

            IsBusy = true;
            try
            {
                var Items = await _categories.GetCategories();
                if (Categories.Count != 0) Categories.Clear();
                foreach (var item in Items) Categories.Add(item);
            }catch(Exception e)
            {
                Debug.WriteLine(e.Message);
            }
            finally
            {
                IsBusy = false;
            }
            

        }
    }

    
    
}
