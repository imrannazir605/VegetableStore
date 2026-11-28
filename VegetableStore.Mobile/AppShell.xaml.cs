
// Provides the GetRequiredService() method for resolving registered services and pages.
using Microsoft.Extensions.DependencyInjection;

// Gives access to our application's page classes.
using VegetableStore.Mobile.Pages;

// Gives access to AuthService, which handles login and logout operations.
using VegetableStore.Mobile.Services;

// Defines the AppShell class, which controls the application's navigation structure.
namespace VegetableStore.Mobile;

// partial means the class is split across multiple files.
// The other part is generated from AppShell.xaml.
public partial class AppShell : Shell
{
    // A private field that holds a reference to AuthService.
    // We use it when the user wants to log out.
    private readonly AuthService _authService;

    // Constructor: runs when an AppShell object is created.
    // IServiceProvider allows us to resolve pages from Dependency Injection.
    // AuthService is automatically provided by Dependency Injection.
    public AppShell(
        IServiceProvider serviceProvider,
        AuthService authService)
    {
        // Loads the UI and navigation definitions written in AppShell.xaml.
        InitializeComponent();

        // Stores the injected AuthService reference for later use.
        _authService = authService;

        // Finds the ShellContent named "Home" in AppShell.xaml.
        // FindByName searches for a XAML element using its x:Name.
        var Home = this.FindByName<ShellContent>("Home");

        // Finds the Account tab defined in AppShell.xaml.
        var Account = this.FindByName<ShellContent>("Account");

        // Finds the Shop tab defined in AppShell.xaml.
        var Shop = this.FindByName<ShellContent>("Shop");

        // Finds the Cart tab defined in AppShell.xaml.
        var Cart = this.FindByName<ShellContent>("Cart");

        // Finds the My Orders tab defined in AppShell.xaml.
        var OrderHistory = this.FindByName<ShellContent>("OrderHistory");

        // Creates a DataTemplate for the Home tab.
        // Whenever Shell needs to display this tab, it resolves MainPage through DI.
        Home.ContentTemplate = new DataTemplate(
            () => serviceProvider.GetRequiredService<MainPage>());


        Profile.ContentTemplate = new DataTemplate(
       () => serviceProvider.GetRequiredService<AccountPage>());
        Shop.ContentTemplate = new DataTemplate(
            () => serviceProvider.GetRequiredService<VegetablesPage>());

        Cart.ContentTemplate = new DataTemplate(
            () => serviceProvider.GetRequiredService<CartPage>());

        OrderHistory.ContentTemplate = new DataTemplate(
            () => serviceProvider.GetRequiredService<OrderHistoryPage>());

        Routing.RegisterRoute(nameof(AddVegetablePage), typeof(AddVegetablePage));

        Routing.RegisterRoute(nameof(VegetableDetailsPage), typeof(VegetableDetailsPage));

        // Registers a navigation route for LoginPage.
        Routing.RegisterRoute(nameof(LoginPage), typeof(LoginPage));

        Routing.RegisterRoute(
            nameof(ForgotPasswordPage),
            typeof(ForgotPasswordPage));

        Routing.RegisterRoute(
            nameof(ResetPasswordPage),
            typeof(ResetPasswordPage));

        // Registers a navigation route for RegisterPage.
        Routing.RegisterRoute(nameof(RegisterPage), typeof(RegisterPage));

        // Registers a navigation route for AdminPage.
        Routing.RegisterRoute(nameof(AdminPage), typeof(AdminPage));

        // Registers a navigation route for CheckoutPage.
        Routing.RegisterRoute(nameof(CheckoutPage), typeof(CheckoutPage));

        Routing.RegisterRoute(
            nameof(ForgotPasswordPage),
            typeof(ForgotPasswordPage));

        Routing.RegisterRoute(
            nameof(VerifyOtpPage),
            typeof(VerifyOtpPage));

        Routing.RegisterRoute(
            nameof(ResetPasswordPage),
            typeof(ResetPasswordPage));
    }
  



    // This event handler runs when the user taps the Logout menu item.
    // async allows us to use await for asynchronous operations.
    // void is used here because this method handles a UI event.
    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        // Displays a confirmation dialog before logging out.
        // The returned bool is true if the user selects Yes.
        bool confirm = await DisplayAlertAsync(
            "Logout",
            "Are you sure you want to logout?",
            "Yes",
            "Cancel");

        // If the user selects Cancel, stop the logout operation.
        if (!confirm)
            return;

        // Try to perform logout while handling possible exceptions.
        try
        {
            // Calls AuthService to remove the saved authentication information.
            // This includes the JWT token and customer information in SecureStorage.
            await _authService.LogoutAsync();

            // Navigates to the Account tab using its absolute Shell route.
            // The // prefix means navigate to a root Shell route.
            await Shell.Current.GoToAsync("//mainpage");
        }
        // Runs if an exception occurs during logout or navigation.
        catch (Exception ex)
        {
            // Displays the actual exception message to help us diagnose the problem.
            await DisplayAlertAsync(
                "Logout Error",
                ex.Message,
                "OK");
        }
    }
}
