
using VegetableStore.Mobile.ViewModels;

namespace VegetableStore.Mobile.Views;

public partial class ProfileView : ContentView
{
    private readonly ProfileViewModel _viewModel;

    public ProfileView(ProfileViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;

        BindingContext = _viewModel;
    }

    public async Task LoadProfileAsync()
    {
        await _viewModel.LoadProfileAsync();
    }

    private async Task TaskAsync()
    {
        await _viewModel.LoadProfileAsync();
    }


    private async void OnBackClicked(object sender, EventArgs e)
    {
        if (Shell.Current.Navigation.NavigationStack.Count > 1)
        {
            await Shell.Current.GoToAsync("mainpage");
        }
        else
        {
            await Shell.Current.GoToAsync("//Home");
        }
    }

}
