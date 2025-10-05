using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Furniture_app.Models.auth.login
{
  public  class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public LoginRequest( string Email
            , string Password)
        {
            this.Email = Email;
            this.Password = Password;
        }
    }
}
