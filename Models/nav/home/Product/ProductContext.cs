using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Furniture_app.Models.nav.home.Product
{
    [JsonSerializable(typeof(List<Product>))]
    internal sealed partial class ProductContext :JsonSerializerContext
    {
    }
}
