
using Microsoft.Extensions.DependencyInjection;

namespace VegetableStore.Mobile
{
    public partial class App : Application
    {

        //the service provider is used to resolve dependencies
        //for the AppShell and other services in the application.
        //It allows for dependency injection, enabling the app to manage
        //its dependencies
        //more effectively and promoting better testability and maintainability.
        private readonly IServiceProvider _serviceProvider;


        // The constructor of the App class takes an IServiceProvider as a parameter.
        public App(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
        }


        // The CreateWindow method is overridden to create a new Window instance for the application.
        protected override Window CreateWindow(IActivationState? activationState)
        {
            var appShell = _serviceProvider.GetRequiredService<AppShell>();

            return new Window(appShell);
        }
    }
}
