using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;


namespace Furniture_app.Models.auth.login
{
    [JsonSerializable(typeof(LoginRequest))]
    internal sealed partial class LoginContext : JsonSerializerContext
    {
    }
}