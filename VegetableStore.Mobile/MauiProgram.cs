
using Microsoft.Extensions.Logging;
using VegetableStore.Mobile.Handlers;
using VegetableStore.Mobile.Pages;
using VegetableStore.Mobile.Services;
using VegetableStore.Mobile.ViewModels;
using VegetableStore.Mobile.Views;

namespace VegetableStore.Mobile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if ANDROID
        var apiBaseUrl = "http://10.0.2.2:5062/";
#else
        var apiBaseUrl = "http://localhost:5062/";
#endif

        // Authentication client: Login and Register
        builder.Services.AddHttpClient<AuthService>(client =>
        {
            client.BaseAddress = new Uri(apiBaseUrl);
        });


        // Order API client: automatically attaches JWT
        builder.Services.AddHttpClient<OrderApiService>(client =>
        {
            client.BaseAddress = new Uri(apiBaseUrl);
        })
            .AddHttpMessageHandler<AuthTokenHandler>();

        // JWT handler
        builder.Services.AddTransient<AuthTokenHandler>();

        // Vegetable API client: automatically attaches JWT
        builder.Services.AddHttpClient<VegetableApiService>(client =>
        {
            client.BaseAddress = new Uri(apiBaseUrl);
        })
        .AddHttpMessageHandler<AuthTokenHandler>();

        // ViewModels and Pages
        builder.Services.AddTransient<VegetablesViewModel>();
        builder.Services.AddTransient<AddVegetableViewModel>();
        builder.Services.AddTransient<MainPageViewModel>();
        builder.Services.AddTransient<AdminViewModel>();
        builder.Services.AddTransient<CartViewModel>();

        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<VegetablesPage>();
        builder.Services.AddTransient<AddVegetablePage>();
        builder.Services.AddTransient<VegetableDetailsPage>();
        builder.Services.AddTransient<CartPage>();
        builder.Services.AddTransient<AdminPage>();
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<RegisterPage>();
        // Password recovery pages
builder.Services.AddTransient<ForgotPasswordPage>();
builder.Services.AddTransient<ResetPasswordPage>();
        // Shared shopping state across all pages
        builder.Services.AddSingleton<CartService>();
        builder.Services.AddSingleton<CatalogFilterService>();
        builder.Services.AddSingleton<WishlistService>();
        builder.Services.AddTransient<OrderHistoryViewModel>();
        builder.Services.AddTransient<OrderHistoryPage>();
        builder.Services.AddTransient<CheckoutViewModel>();
        builder.Services.AddTransient<CheckoutPage>();
        builder.Services.AddTransient<CartViewModel>();
        builder.Services.AddTransient<OrdersStatusViewModel>();
        builder.Services.AddTransient<OrdersStatusPage>();
        builder.Services.AddTransient<WishlistPage>();
        builder.Services.AddTransient<AccountPage>();
        builder.Services.AddTransient<ProfileViewModel>();
        builder.Services.AddTransient<ProfileView>();
        builder.Services.AddTransient<ForgotPasswordPage>();
        builder.Services.AddTransient<ResetPasswordPage>();

        // Shared cart across all pages
        builder.Services.AddSingleton<CartService>();

        // One Shell instance for the application
        builder.Services.AddSingleton<AppShell>();
#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
