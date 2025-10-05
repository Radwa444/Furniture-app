using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Furniture_app.ViewModels
{
    public partial class BaseViewModel : ObservableObject
    {
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsNotBusy))]
        public bool isBusy;
        [ObservableProperty]
        private bool isLoading = false;
        [ObservableProperty]
        private bool isSuccess = false;
        [ObservableProperty]
        private bool hasError=false;
        [ObservableProperty]
        private string messageError = string.Empty;


        public bool IsNotBusy => !isBusy ;
        public bool ShowFrom => !isLoading && !isSuccess && !hasError;
        public bool ShowLoading => isLoading;
        public bool ShowSuccess => isSuccess;
        public bool ShowError => hasError && !isLoading;
        

         public void SetSuccessState()
        {
            isSuccess = true;
            isLoading = false;
            isBusy = false;
            hasError = false;
            messageError = string.Empty;
            NotifyUIStateChanged();

        }
        public void SetErrorState(string message,string errorType= "GENERAL_ERROR")
        {
            hasError = true;
            isLoading = false;
            isBusy = false;
            isSuccess = false;
            messageError = message;
            NotifyUIStateChanged();
        }
        public void SetLoadingState()
        {
            isLoading = true;
            isBusy = true;
            isSuccess = false;
            hasError = false;
            messageError = string.Empty;
            NotifyUIStateChanged();
        }

        public void ResetState()
        {
            isLoading = false;
            isBusy = false;
            isSuccess = false;
            hasError = false;
            messageError = string.Empty;
            NotifyUIStateChanged();
        }

        [RelayCommand]
        protected void NotifyUIStateChanged()
        {
            OnPropertyChanged(nameof(ShowFrom));
            OnPropertyChanged(nameof(ShowLoading));
            OnPropertyChanged(nameof(ShowSuccess));
            OnPropertyChanged(nameof(ShowError));
            OnPropertyChanged(nameof(IsNotBusy));

        }



    }
}
