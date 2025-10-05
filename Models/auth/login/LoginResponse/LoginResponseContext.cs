using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Furniture_app.Models.auth.login.LoginResponse
{
    [JsonSerializable(typeof(LoginResponse))]
    internal sealed partial class LoginResponseContext :JsonSerializerContext
    {
    }
}
