using Microsoft.Extensions.Logging;
using Furniture_app.Servies.interfaces;
using Furniture_app.Models.nav.home.Product;
using Furniture_app.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Furniture_app.Servies.concrete
{
    public class ProductService : BaseApiService, IProducts
    {
        public ProductService(HttpClient httpClient, ILogger<ProductService> logger) : base(httpClient, logger)
        {
           if (_httpClient.BaseAddress == null) _httpClient.BaseAddress = new Uri(Constants.BaseUrl);

        }

        public async Task<List<Product>> GetAllProductsByCategory(int idCategory)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{Constants.Categories}/{idCategory}/{Constants.Products}");
                return await HandleResponse<List<Product>>(response);
            }
            catch (Exception ex)
            {
                _logger.LogError("GetAllProductsByCategory failed: {Message}", ex.Message);
                return new List<Product>();
            }

        }
        public async Task<Product> GetProductById(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{Constants.Products}/{id}");
                return await HandleResponse<Product>(response);

            }
            catch (Exception ex)
            {
                _logger.LogError("GetProductById failed: {Message}", ex.Message);
                return new Product();

            }
        }
        public async Task<List<Product>> GetProducts()
        {
            try
            {
                var response = await _httpClient.GetAsync(Constants.Products);
                return await HandleResponse<List<Product>>(response);
            }
            catch (Exception ex)
            {
                _logger.LogError("GetProducts failed: {Message}", ex.Message);
                return new List<Product>();
            }

        }


        public async Task<Product> GetProductsBySlug(string slug)
        {
            try
            {
                var response = await _httpClient.GetAsync(Constants.Products + "/slug/" + slug);
                return await HandleResponse<Product>(response);
            }
            catch (Exception ex)
            {
                _logger.LogError("GetProductsByCategorySlug failed: {Message}", ex.Message);
                return new Product();
            }

        }
    }
}
