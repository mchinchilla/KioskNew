using Microsoft.Maui.Devices;
#if WINDOWS
using Microsoft.UI.Windowing;
using Microsoft.UI;
using Windows.Graphics;
#endif

namespace KioskNew
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = new Window(new MainPage()) { Title = "KioskNew" };

#if WINDOWS
            #if DEBUG
            // Use a reasonable debug size so the window is normal in development
            window.Width = 1280;
            window.Height = 800;
            #else
            // In Release, size to monitor and position at (0,0)
            window.Width = DeviceDisplay.MainDisplayInfo.Width / DeviceDisplay.MainDisplayInfo.Density;
            window.Height = DeviceDisplay.MainDisplayInfo.Height / DeviceDisplay.MainDisplayInfo.Density;
            window.X = 0;
            window.Y = 0;
            #endif

            window.Created += (s, e) =>
            {
                var nativeWindow = window.Handler?.PlatformView as Microsoft.UI.Xaml.Window;
                if (nativeWindow is null) return;
                var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(nativeWindow);
                var winId = Win32Interop.GetWindowIdFromWindow(hwnd);
                var appWindow = AppWindow.GetFromWindowId(winId);
                if (appWindow is not null)
                {
#if !DEBUG
                    appWindow.SetPresenter(AppWindowPresenterKind.FullScreen);
#endif
                }
            };
#endif

#if MACCATALYST
            window.MaximumWidth = double.PositiveInfinity;
            window.MaximumHeight = double.PositiveInfinity;
#endif
            return window;
        }
    }
}
