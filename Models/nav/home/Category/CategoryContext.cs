using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Furniture_app.Models.nav.home.Category
{
    [JsonSerializable(typeof(List<Category>))]
    internal sealed partial class CategoryContext : JsonSerializerContext
    {
    }
}
