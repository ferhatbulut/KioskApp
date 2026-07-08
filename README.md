# KioskApp

KioskApp is a Windows desktop kiosk application implemented in C# using WPF and the WebView2 browser control. It is intended for single-purpose terminals (information kiosks, check-in stations, digital signage) and is built to run full-screen with restricted access to the underlying OS.

## Table of contents
- About
- Features
- Tech stack
- Requirements
- Getting started (build & run)
- Configuration (config.json)
- Deployment (Windows kiosk tips)
- Troubleshooting
- Contributing
- License

## About
KioskApp provides a simple, extendable kiosk browser that cycles through configured websites. It uses WPF for the UI and Microsoft.Web.WebView2 for rendering web content. The project includes a secure exit overlay (password-protected) to prevent unauthorized closing of the app.

## Features
- WPF desktop app with a single MainWindow configured for full-screen kiosk use
- WebView2-based browser (tabs replaced by rotation through a list of sites)
- Password-protected exit overlay (Ctrl+Shift+Q to trigger)
- Rotation timer configurable per-site
- Loads `config.json` from the application folder to define sites and rotation speed

## Tech stack
- Language: C#
- Platform / Target Framework: .NET 10 (TargetFramework: net10.0-windows)
- UI: WPF (UseWPF=true in the project)
- Browser control: Microsoft.Web.WebView2 NuGet package
- Build: dotnet CLI or Visual Studio 2022/2023

## Requirements
- Windows 10 or later (x86/x64/ARM as supported by .NET runtime)
- .NET SDK 10.x (matching net10.0-windows)
- Microsoft Edge WebView2 Runtime installed on the target machine (required by the WebView2 control)
- Visual Studio 2022/2023 or VS Code with C# extensions for development (optional)

Note: The project file (KioskApp.csproj) targets net10.0-windows and enables WPF. Confirm your installed .NET SDK with `dotnet --list-sdks`.

## Getting started (build & run)
1. Clone the repository:
   git clone https://github.com/ferhatbulut/KioskApp.git
   cd KioskApp

2. Restore and build with the .NET CLI:
   dotnet restore
   dotnet build --configuration Release

3. Run from the CLI for development:
   dotnet run --project KioskApp.csproj

   Or open the solution in Visual Studio and press F5 / Start Debugging.

4. The app will create or read `config.json` from the application folder (the project copies config.json to output). See Configuration below.

## Configuration (config.json)
KioskApp loads website rotation settings from a `config.json` file located next to the executable. The project includes logic in MainWindow.xaml.cs to deserialize a simple configuration structure.

Example config.json format:

{
  "RotationSpeedDefaultSeconds": 15,
  "Websites": [
    { "Url": "https://example.com", "DurationSeconds": 20 },
    { "Url": "https://wikipedia.org", "DurationSeconds": 10 }
  ]
}

- RotationSpeedDefaultSeconds: default seconds used when a website entry doesn't specify DurationSeconds.
- Websites: array of { Url, DurationSeconds } objects that the app will cycle through.

If config.json is missing or invalid, the app falls back to a default site (https://wikipedia.org) and a 10-second rotation.

Security note: The default password used in MainWindow.xaml.cs is set as a constant `KIOSK_PASSWORD` (currently "secret"). For production, change this to a secure value and consider moving it to a protected store or secure provisioning mechanism.

## Deployment (Windows kiosk tips)
For production kiosk devices, follow these recommendations to lock down the system and ensure the app starts automatically:

1. Install the Microsoft Edge WebView2 Runtime on the device: https://developer.microsoft.com/microsoft-edge/webview2/#download-section
2. Configure automatic sign-in (if needed) using a dedicated kiosk user account.
3. Use Windows Assigned Access (Settings → Accounts → Family & other users → Set up a kiosk) to restrict the device to a single app. Note: Assigned Access supports UWP apps directly; for classic Win32 (WPF) apps, consider using shell replacement or provisioning scripts.
4. Configure the kiosk user to launch KioskApp on login (Task Scheduler or a Run key / startup shortcut pointing to the app executable).
5. Consider replacing the shell (explorer.exe) with the kiosk app for stricter lockdown or using Group Policy/Intune to restrict access.
6. Disable common hotkeys and limit installed apps to reduce escape paths (use AppLocker, policies).
7. Ensure the KIOSK_PASSWORD is provisioned securely and not stored in source control.

## Troubleshooting
- WebView2 initialization errors: The app displays a message if WebView2 fails to initialize. Verify the WebView2 runtime is installed and that required OS updates are present.
- Build failures: Confirm the installed .NET SDK matches net10.0-windows. Run `dotnet --info` and compare SDK versions.
- Debugging: Set `IS_DEVELOPMENT_MODE` to true in MainWindow.xaml.cs for windowed mode and an escape backdoor while developing.

## Contributing
Contributions are welcome. Suggested workflow:
1. Fork the repository and open an issue to discuss non-trivial features.
2. Create a branch: `git checkout -b feature/your-feature`
3. Run and test locally (unit tests, manual QA).
4. Keep commits focused and write clear commit messages.
5. Open a pull request describing the change and any migration notes.

Before you submit changes that affect security (password handling, kiosk lockdown), coordinate with the repo owner to ensure a secure deployment plan.

See CONTRIBUTING.md for further details.

## License
This repository includes an MIT license file by default. If you prefer a different license, update LICENSE accordingly or contact the repository owner.

## Contact
Open an issue in this repository for questions, feature requests, or bug reports.

