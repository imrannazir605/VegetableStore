using Microsoft.Maui.ApplicationModel;
using Microsoft.UI.Xaml;
using Microsoft.Windows.AppLifecycle;
using System.Diagnostics;
using System.Net;
using VegetableStore.Mobile.Pages;
using Windows.ApplicationModel.Activation;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace VegetableStore.Mobile.WinUI
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public partial class App : MauiWinUIApplication
    {
        /// <summary>
        /// Initializes the singleton application object.  This is the first line of authored code
        /// executed, and as such is the logical equivalent of main() or WinMain().
        /// </summary>
        public App()
        {
            this.InitializeComponent();

            string exePath = Process.GetCurrentProcess()
                .MainModule?.FileName ?? string.Empty;

            if (!string.IsNullOrWhiteSpace(exePath))
            {
                string logo = exePath + ",0";

                ActivationRegistrationManager.RegisterForProtocolActivation(
                    "vegetablestore",
                    logo,
                    "Vegetable Store",
                    exePath);
            }
        }
        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();


        protected override void OnLaunched(
            Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            string? email = null;
            string? token = null;

            var activationArgs = AppInstance.GetCurrent()
                .GetActivatedEventArgs();

            Debug.WriteLine($"Activation kind: {activationArgs.Kind}");

            Debug.WriteLine("Command-line arguments:");

            foreach (string argument in Environment.GetCommandLineArgs())
            {
                Debug.WriteLine($"ARG: {argument}");
            }

            if (activationArgs.Kind == ExtendedActivationKind.Protocol &&
                activationArgs.Data is ProtocolActivatedEventArgs protocolArgs)
            {
                Uri resetUri = protocolArgs.Uri;

                //Debug.WriteLine($"Activation kind: {activationArgs.Kind}");

                // Verify that this is our password-reset link.
                if (resetUri.Scheme == "vegetablestore" &&
                    resetUri.Host == "reset-password")
                {
                    var queryValues = new Dictionary<string, string>(
                        StringComparer.OrdinalIgnoreCase);

                    // Extract the query parameters.
                    foreach (string item in resetUri.Query.TrimStart('?')
                                 .Split('&', StringSplitOptions.RemoveEmptyEntries))
                    {
                        var parts = item.Split('=', 2);

                        string key = WebUtility.UrlDecode(parts[0]);
                        string value = parts.Length > 1
                            ? WebUtility.UrlDecode(parts[1])
                            : string.Empty;

                        if (!queryValues.TryAdd(key, value))
                        {
                            queryValues.Clear();
                            break;
                        }
                    }

                    queryValues.TryGetValue("email", out email);
                    queryValues.TryGetValue("token", out token);
                }
            }

            // Start the normal MAUI application.
            base.OnLaunched(args);

            // Navigate only when both values are available.
            if (!string.IsNullOrWhiteSpace(email) &&
                !string.IsNullOrWhiteSpace(token))
            {
                MainThread.BeginInvokeOnMainThread(async () =>
                {
                    await Shell.Current.GoToAsync(
                        nameof(ResetPasswordPage),
                        new Dictionary<string, object>
                        {
                            ["email"] = email,
                            ["token"] = token
                        });
                });
            }
        }

    }

}
