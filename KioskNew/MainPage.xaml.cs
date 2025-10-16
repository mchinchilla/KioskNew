using System;
#if WINDOWS
using Microsoft.UI.Xaml.Controls;
#endif

namespace KioskNew
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            blazorWebView.HandlerChanged += BlazorWebView_HandlerChanged;
            blazorWebView.Loaded += BlazorWebView_Loaded;
        }

        private void BlazorWebView_HandlerChanged(object? sender, EventArgs e)
        {
            BlazorWebView_Loaded(sender, e);
        }

        private void BlazorWebView_Loaded(object? sender, EventArgs e)
        {
#if ANDROID
            TryConfigureAndroid();
#elif WINDOWS
            TryConfigureWindows();
#elif IOS || MACCATALYST
            TryConfigureApple();
#endif
        }

#if ANDROID
        private void TryConfigureAndroid()
        {
            if (blazorWebView?.Handler?.PlatformView is Android.Webkit.WebView webView)
            {
                var settings = webView.Settings;
                settings.BuiltInZoomControls = false;
                settings.DisplayZoomControls = false;
                settings.SetSupportZoom(false);
                settings.UseWideViewPort = false;
                settings.LoadWithOverviewMode = false;
                webView.LongClickable = false;
                webView.HapticFeedbackEnabled = false;
                webView.VerticalScrollBarEnabled = false;
                webView.HorizontalScrollBarEnabled = false;
                webView.ScrollBarStyle = Android.Views.ScrollbarStyles.OutsideOverlay;
                webView.OverScrollMode = Android.Views.OverScrollMode.Never;
                webView.SetOnLongClickListener(new NoOpLongClickListener());
            }
        }

        private class NoOpLongClickListener : Java.Lang.Object, Android.Views.View.IOnLongClickListener
        {
            public bool OnLongClick(Android.Views.View? v) => true;
        }
#endif

#if WINDOWS
        private async void TryConfigureWindows()
        {
            if (blazorWebView?.Handler?.PlatformView is WebView2 webView2)
            {
                if (webView2.CoreWebView2 is null)
                {
                    await webView2.EnsureCoreWebView2Async();
                }
                var core = webView2.CoreWebView2;
                if (core is not null)
                {
                    core.Settings.IsZoomControlEnabled = false;
                    core.Settings.IsPinchZoomEnabled = false;
                    core.Settings.IsSwipeNavigationEnabled = false;
                    core.Settings.AreDefaultContextMenusEnabled = false;
                    core.Settings.AreDevToolsEnabled = false;
                }

                // Hide scrollbars via CSS injection as a fallback
                var css = "::-webkit-scrollbar{width:0;height:0}";
                var script = $"var style=document.createElement('style');style.innerHTML=\"{css}\";document.head.appendChild(style);";
                core?.AddScriptToExecuteOnDocumentCreatedAsync(script);
            }
        }
#endif

#if IOS || MACCATALYST
        private void TryConfigureApple()
        {
            if (blazorWebView?.Handler?.PlatformView is WebKit.WKWebView wk)
            {
                wk.AllowsBackForwardNavigationGestures = false;
                wk.ScrollView.ScrollEnabled = false;
                wk.ScrollView.Bounces = false;
                wk.AllowsLinkPreview = false;
            }
        }
#endif
    }
}
