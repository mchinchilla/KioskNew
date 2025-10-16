using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;

namespace KioskNew
{
    [Activity(
        Theme = "@style/Maui.SplashTheme",
        MainLauncher = true,
        ScreenOrientation = ScreenOrientation.Portrait,
        ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density
    )]
    public class MainActivity : MauiAppCompatActivity
    {
        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            // Keep the screen on and enter immersive kiosk mode
            Window?.AddFlags(WindowManagerFlags.KeepScreenOn | WindowManagerFlags.TurnScreenOn);
#if !DEBUG
            Window?.AddFlags(WindowManagerFlags.Fullscreen);
            Window?.AddFlags(WindowManagerFlags.Secure); // Prevent screenshots / recents preview
            SetImmersive();
#endif
        }

        protected override void OnResume()
        {
            base.OnResume();
#if !DEBUG
            SetImmersive();
#endif
        }

        public override void OnWindowFocusChanged(bool hasFocus)
        {
            base.OnWindowFocusChanged(hasFocus);
            if (hasFocus)
            {
#if !DEBUG
                SetImmersive();
#endif
            }
        }

        public override void OnBackPressed()
        {
            // Block hardware back to avoid navigating out of kiosk
            // base.OnBackPressed(); // Intentionally not calling base
        }

        private void SetImmersive()
        {
            if (Window is null) return;

            var decorView = Window.DecorView;
            var uiOptions = (StatusBarVisibility)(
                SystemUiFlags.LayoutStable |
                SystemUiFlags.LayoutHideNavigation |
                SystemUiFlags.LayoutFullscreen |
                SystemUiFlags.HideNavigation |
                SystemUiFlags.Fullscreen |
                SystemUiFlags.ImmersiveSticky);
            decorView.SystemUiVisibility = uiOptions;
        }
    }
}
