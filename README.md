# KioskNew

Modern .NET MAUI + Blazor kiosk app for banking queue ticket generation.

## Features
- Tailwind UI via CDN for rapid styling
- Card-based, touch-friendly menu and command buttons
- Inline SVG icons (no external dependencies)
- Optional configurable background (gradient or image)
- Kiosk hardening (Release builds):
  - Android: immersive full-screen, keep screen on, secure window (no screenshots), back button disabled
  - Windows: full-screen presenter
- Developer-friendly (Debug builds):
  - Android: no forced immersive/fullscreen
  - Windows: normal window `1280x800`
- Scrollbars hidden in WebView and CSS for kiosk look

## Project structure
- `KioskNew/Components/Pages/Home.razor` – main UI (cards, menu, background)
- `KioskNew/wwwroot/index.html` – host page, Tailwind, background config hook
- `KioskNew/wwwroot/touch.css` – touch/scrollbar tweaks
- `KioskNew/Platforms/Android/MainActivity.cs` – kiosk flags for Android (Release only)
- `KioskNew/App.xaml.cs` – window sizing/full-screen on Windows
- `KioskNew/MainPage.xaml(.cs)` – BlazorWebView instance hardening per platform
- `KioskNew/wwwroot/logo-wide.svg`, `KioskNew/wwwroot/logo.svg` – sample logos
- `KioskNew/wwwroot/backgrounds/bank-hero.svg` – sample background image (SVG)

## Background configuration
`Home.razor` reads background options from `window.getKioskBgConfig()` at startup. A default sample is provided in `wwwroot/index.html`.

Example override (edit `wwwroot/index.html`):

```html
<script>
  window.getKioskBgConfig = () => ({
    enabled: true,
    type: 'image', // 'gradient' | 'image' | 'none'
    imageUrl: '/backgrounds/bank-hero.svg',
    opacity: 1.0,
    blur: 0,
    overlay: 'light' // 'none' | 'light' | 'dark'
  });
  // Or disable with: () => ({ enabled: false })
</script>
```

## Logos
- Header uses `logo-wide.svg`. Replace with your brand asset at the same path, or adjust the `<picture>` in `Home.razor`.

## Touch and scrollbars
- `wwwroot/touch.css` enlarges touch targets and hides scrollbars globally. In development you can comment out the global `overflow: hidden` and scrollbar rules.

## Build and run
- Requirements: .NET 10 SDK, MAUI workload installed
- Run on any platform supported by MAUI (Android, iOS, macOS (Catalyst), Windows)
- Debug builds: normal window on Windows, no immersive mode on Android
- Release builds: full-screen kiosk

## Notes
- Tailwind is included via CDN for simplicity. For offline/production builds, consider a local Tailwind build with purging.
- Ticket printing is stubbed in `IssueTicket` in `Home.razor`. Integrate with your queue/print service.
