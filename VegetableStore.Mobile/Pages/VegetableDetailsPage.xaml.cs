
using VegetableStore.Mobile.Models;
using VegetableStore.Mobile.ViewModels;

namespace VegetableStore.Mobile.Pages;

public partial class VegetableDetailsPage : ContentPage, IQueryAttributable
{
    public VegetableDetailsPage()
    {
        InitializeComponent();
    }

    public void ApplyQueryAttributes(
        IDictionary<string, object> query)
    {
        if (query.TryGetValue("SelectedVegetable", out var value)
            && value is Vegetable vegetable)
        {
            BindingContext = vegetable;
        }
    }
    private async void OnBackHome(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//mainpage");
    }
}
