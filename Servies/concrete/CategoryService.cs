using Furniture_app.Servies.interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Furniture_app.Models.nav.home.Category;
using Furniture_app.Models.nav.home.Product;
using Furniture_app.Utilities;

namespace Furniture_app.Servies.concrete
{
    internal class CategoryService : BaseApiService , ICategories
    {
        public CategoryService(HttpClient httpClient, ILogger<CategoryService> logger) 
            : base(httpClient, logger)
        {
            if (_httpClient.BaseAddress == null) 
                _httpClient.BaseAddress = new Uri(Constants.BaseUrl); 
        }
      

        public async Task<List<Category>> GetCategories()
        {
            try
            {
                var response = await _httpClient.GetAsync(Constants.Categories);

                return await HandleResponse<List<Category>>(response);
            }
            catch (Exception ex)
            {
                _logger.LogError("GetCategories failed: {Message}", ex.Message);
                return new List<Category>();

            }
        }

        public async Task<Category> GetCategoryById(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{Constants.Categories}/{id}");
                return await HandleResponse<Category>(response);
            }
            catch (Exception ex)
            {
                _logger.LogError("GetCategoryById failed: {Message}", ex.Message);
                return new Category();
            }

        }

        public async Task<Category> GetCategoryBySlug(string slug)
        {
            try
            {
                var response = await _httpClient.GetAsync(Constants.Categories + "/slug/" + slug);
                return await HandleResponse<Category>(response);
            }
            catch (Exception ex)
            {
                _logger.LogError("GetCategoryBySlug failed: {Message}", ex.Message);
                return new Category();

            }
        }

    }
}
