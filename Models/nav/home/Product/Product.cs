using System;
using Furniture_app.Models.nav.home.Category;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CategoryModel = Furniture_app.Models.nav.home.Category.Category;

namespace Furniture_app.Models.nav.home.Product
{
   public class Product
    {
        public int Id { get; set; }
        public string Title { get; set; }= string.Empty;
        public string Slug { get; set; } = string.Empty;
        public int Price { get; set; }
        public string Description { get; set; } = string.Empty;
        public CategoryModel Category { get; set; } = new CategoryModel();
        public List<string> Images { get; set; }= new List<string>();


        public string ShortTitle
        {
            get
            {
                if (string.IsNullOrEmpty(Title))
                    return string.Empty;

                int spaceIndex = Title.IndexOf(' ');
                return spaceIndex > 0 ? Title.Substring(0, spaceIndex) + "..." : Title;
            }
        }
    }
}
