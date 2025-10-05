namespace Furniture_app
{
    public partial class App : Application
    {
        public App(AppShell appSell)
        {

            InitializeComponent();
            Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping("NoBorder", (handler, view) =>
            {
#if ANDROID
                handler.PlatformView.Background = null;
#elif IOS
            handler.PlatformView.BorderStyle = UIKit.UITextBorderStyle.None;
#endif
            });

            MainPage = appSell;
        }
    }
}
