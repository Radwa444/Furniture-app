using Furniture_app.Models.auth.login;
using Furniture_app.Models.auth.login.LoginResponse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Furniture_app.Servies.interfaces
{
   public interface IAuthService
    {
        Task<LoginResponse> Login(LoginRequest loginRequest);
        Task Logout();
        Task<bool> IsUserAuthenticated();
        Task<string> GetToken();
    }
}
