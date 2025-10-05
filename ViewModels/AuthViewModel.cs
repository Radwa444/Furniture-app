using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Furniture_app.Models.auth.login;
using Furniture_app.Servies.interfaces;
using Furniture_app.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Furniture_app.ViewModels
{
    public partial class AuthViewModel(IAuthService authService) : BaseViewModel
    {
        private readonly IAuthService _authService = authService;
        [ObservableProperty]
        private string email = string.Empty;
        [ObservableProperty]
        private string password = string.Empty;

        [RelayCommand]
        async Task SignInClick()
        {
            if (isBusy) return;
            isBusy = true;
            Loading();
            try
            {
                if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
                {
                    SetErrorState("Please enter both email and password");
                    await Shell.Current.DisplayAlert("Error", "Please enter both email and password", "OK");
                    return;

                }
                LoginRequest request = new(Email, Password);
                var response = await _authService.Login(request);
                if (response == null || string.IsNullOrEmpty(response.access_token))
                {
                    await Shell.Current.DisplayAlert("Error", "Invalid login response", "OK");
                    return;
                }
                await SecureStorage.SetAsync(Constants.AuthToken, response.access_token);
                await HandleLoginSuccess();


            }
            catch (Exception ex)
            {
                await HandelleLoginError(ex.Message);
            }
            finally
            {
                ResetState();
                NotifyUIStateChanged();




            }
        }
        private async Task HandleLoginSuccess()
        {
            SetSuccessState();
            await Shell.Current.DisplayAlert("Success", "Login successful", "OK");
            await Task.Delay(1000);
            await Shell.Current.GoToAsync(Constants.HomePageRoute);

        }
        private async Task HandelleLoginError(string message)
        {
            SetErrorState(message);
           await Shell.Current.DisplayAlert("Error", message, "OK");

        }
        private void Loading()
        {
            SetLoadingState();
            
        }
    }
}
