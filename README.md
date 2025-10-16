# KioskNew

A .NET MAUI multi-platform kiosk-style app. Targets Android, iOS, macOS (Catalyst), and Windows.

## Overview
- Modern card-based Home screen.
- Configurable background (image/gradient/overlay).
- On-screen numeric pad for entering National ID/DNI/License in the format `XXXX-XXXX-XXXXX`.

## Features
- Numeric Pad component: `Components/Controls/NumericPad.razor`
  - Rounded circular numeric buttons in a 3x4 grid.
  - Vertical `OK` button spans all 4 rows (true rowspan effect) to the right.
  - Masked display `XXXX-XXXX-XXXXX` (stored value is digits only).
  - Placeholder: `0801-1990-00590` (configurable).
  - Two-way bindable `Value` and `OnSubmit` callback.
  - Small, compact layout with tight spacing; responsive sizes for tablet/desktop.

## Usage
The numeric pad is already integrated into the Home page.

- Component file: `KioskNew/Components/Controls/NumericPad.razor`
- Usage in `Home.razor`:

```razor
<NumericPad Value="_enteredId"
            ValueChanged="(v => _enteredId = v)"
            OnSubmit="SubmitIdAsync"
            Label="Enter your ID"
            Placeholder="0801-1990-00590"
            SubmitText="OK" />
```

- Handle submit in `Home.razor`:

```csharp
private async Task SubmitIdAsync(string value)
{
    _enteredId = value; // raw digits
    await IssueTicket($"id:{FormattedId}"); // formatted value used in ticketing
}
```

## Customization
`NumericPad` parameters:
- `Value` (string): Raw digits (no dashes). Use with `ValueChanged` for two-way binding.
- `OnSubmit` (EventCallback<string>): Invoked with raw digits when complete (13 digits).
- `Label` (string): Caption above the display.
- `Placeholder` (string): Placeholder shown when empty (default `0801-1990-00590`).
- `ShowSubmit` (bool): Show/hide the `OK` button.
- `SubmitText` (string): Text of the `OK` button.

Styling:
- Tailwind utility classes are used for layout/spacing/rounded corners. Adjust sizes or spacings by tweaking classes in `NumericPad.razor`.

## Build and Run
Prerequisites:
- .NET 10 SDK (Preview) with .NET MAUI workloads installed.
- Platform-specific tooling (Android SDKs, Xcode, Windows SDK) as needed.

Common steps:
1. Restore dependencies
2. Select target framework (e.g., `net10.0-android`) and deploy from your IDE

Example CLI (optional):
```bash
# Restore
dotnet restore
# Android
dotnet build KioskNew/KioskNew.csproj -f net10.0-android
# Windows
dotnet build KioskNew/KioskNew.csproj -f net10.0-windows10.0.19041.0
```

## Project Structure
- `KioskNew/Components/Pages/Home.razor` – Home screen with side-by-side numeric pad and card deck
- `KioskNew/Components/Controls/NumericPad.razor` – Reusable numeric keypad component
- `KioskNew/Components/_Imports.razor` – Component usings

## Notes
- The `OK` button occupies the full right column and the full height of the keypad (4 rows).
- The display input is read-only and uses a placeholder to guide users.

## Contributing
Pull requests are welcome. Please open an issue to discuss changes.

## License
MIT (or your preferred license).
