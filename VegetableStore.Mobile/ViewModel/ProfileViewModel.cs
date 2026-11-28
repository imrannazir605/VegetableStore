
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using VegetableStore.Mobile.Services;

namespace VegetableStore.Mobile.ViewModels;

public class ProfileViewModel : INotifyPropertyChanged
{
    private readonly AuthService _authService;

    private string _fullName = string.Empty;
    private string _email = string.Empty;

    public event PropertyChangedEventHandler? PropertyChanged;

    public string FullName
    {
        get => _fullName;
        set
        {
            _fullName = value;
            OnPropertyChanged();
        }
    }

    public string Email
    {
        get => _email;
        set
        {
            _email = value;
            OnPropertyChanged();
        }
    }

    public ICommand LogoutCommand { get; }

    public ProfileViewModel(AuthService authService)
    {
        _authService = authService;

        LogoutCommand = new Command(
             async () => await LogoutAsync());
    }

    public async Task LoadProfileAsync()
    {
        FullName = await SecureStorage.GetAsync("full_name")
                   ?? string.Empty;

        Email = await SecureStorage.GetAsync("email")
                ?? string.Empty;
    }


    // Logout the user and navigate to the main page.
    private async Task LogoutAsync()
    {
        bool confirm = await Shell.Current.DisplayAlertAsync(
            "Logout",
            "Are you sure you want to logout?",
            "Yes",
            "Cancel");

        if (!confirm)
            return;

        await _authService.LogoutAsync();

        await Shell.Current.GoToAsync("//mainpage");
    }

    private void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }
}
