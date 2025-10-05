using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Furniture_app.Servies.interfaces
{
  public  interface IBaseApiService
    {
        Task<T> HandleResponse<T>(HttpResponseMessage httpResponse);
        StringContent CreateJsonContext<T>(T data);
        void AddAuthHeader(string token);
    }
}
