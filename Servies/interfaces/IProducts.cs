using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductModel= Furniture_app.Models.nav.home.Product.Product;

namespace Furniture_app.Servies.interfaces
{
 public interface IProducts
    {
        Task<List<ProductModel>> GetProducts();
        Task<ProductModel> GetProductById(int id);
        Task<ProductModel> GetProductsBySlug(string slug);
        Task<List<ProductModel>> GetAllProductsByCategory(int idCategory);


    }
}
