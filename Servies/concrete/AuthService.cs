using Furniture_app.Models.auth.login;
using Furniture_app.Models.auth.login.LoginResponse;
using Furniture_app.Servies.interfaces;
using Furniture_app.Utilities;
using Microsoft.Extensions.Logging;

namespace Furniture_app.Servies.concrete
{
    public class AuthService : BaseApiService, IAuthService
    {
        public AuthService(HttpClient httpClient, ILogger<AuthService> logger) : base(httpClient, logger)
        {
            if (_httpClient.BaseAddress == null)
            {
                _httpClient.BaseAddress = new Uri(Constants.BaseUrl);
            }
            ;

        }
        public async Task<string> GetToken()
        {
            return await SecureStorage.GetAsync(Constants.AuthToken) ?? string.Empty;
        }

        async Task<bool> IAuthService.IsUserAuthenticated()
        {
            var token = await GetToken();
            return !string.IsNullOrEmpty(token);

        }

        async Task<LoginResponse> IAuthService.Login(LoginRequest loginRequest)
        {
            try
            {
                var context = CreateJsonContext(loginRequest);
                var response = await _httpClient.PostAsync(Constants.Auth, context);
                return await HandleResponse<LoginResponse>(response);
            }
            catch (Exception ex)
            {
                _logger.LogError("Login failed: {Message}", ex.Message);
                throw;
            }
        }
        async Task IAuthService.Logout()
        {
            await SecureStorage.SetAsync(Constants.AuthToken, string.Empty);
        }
    }
}
