using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CategoryModel = Furniture_app.Models.nav.home.Category.Category;

namespace Furniture_app.Servies.interfaces
{
    public interface ICategories
    {
        Task<List<CategoryModel>> GetCategories();
        Task<CategoryModel> GetCategoryById(int id);
        Task<CategoryModel> GetCategoryBySlug(string slug);
        
    }
}
