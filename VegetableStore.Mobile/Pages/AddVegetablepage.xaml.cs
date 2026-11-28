using VegetableStore.Mobile.Models;
using VegetableStore.Mobile.ViewModels;

namespace VegetableStore.Mobile.Pages;

[QueryProperty(nameof(SelectedVegetable), "SelectedVegetable")]
public partial class AddVegetablePage : ContentPage
{
    private readonly AddVegetableViewModel _viewModel;

    private Vegetable? _selectedVegetable;

    public Vegetable? SelectedVegetable
    {
        get => _selectedVegetable;
        set
        {
            _selectedVegetable = value;

            if (value != null)
                LoadVegetableForEditing(value);
        }
    }

    public AddVegetablePage(AddVegetableViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _viewModel.LoadCategoriesAsync();

        if (_selectedVegetable != null)
        {
            LoadVegetableForEditing(_selectedVegetable);
        }

        UpdatePageTitle();
    }

    private void LoadVegetableForEditing(Vegetable vegetable)
    {
        _viewModel.VegetableId = vegetable.Id;

        _viewModel.Name = vegetable.Name;
        _viewModel.Price = vegetable.Price;
        _viewModel.Quantity = vegetable.Quantity;

        _viewModel.ImageUrl = vegetable.ImageUrl;
        _viewModel.Description = vegetable.Description;
        _viewModel.Benefits = vegetable.Benefits;
        _viewModel.Disadvantages = vegetable.Disadvantages;
        _viewModel.NutritionalInfo = vegetable.NutritionalInfo;
        _viewModel.StorageTips = vegetable.StorageTips;

        NameEntry.Text = vegetable.Name;
        PriceEntry.Text = vegetable.Price.ToString();
        QuantityEntry.Text = vegetable.Quantity.ToString();

        DescriptionEntry.Text = vegetable.Description;
        BenefitsEntry.Text = vegetable.Benefits;
        DisadvantagesEntry.Text = vegetable.Disadvantages;
        NutritionalInfoEntry.Text = vegetable.NutritionalInfo;
        StorageTipsEntry.Text = vegetable.StorageTips;

        _viewModel.SelectedCategory =
            _viewModel.Categories.FirstOrDefault(
                c => c.Id == vegetable.CategoryId);

        CategoryPicker.SelectedItem = _viewModel.SelectedCategory;

        if (!string.IsNullOrWhiteSpace(vegetable.ImageUrl))
        {
            _viewModel.ImageStatus = "Existing image";
        }

        UpdatePageTitle();
    }

    private void UpdatePageTitle()
    {
        Title = _viewModel.IsEditMode
            ? "Edit Vegetable"
            : "Add Vegetable";

        SaveButton?.SetValue(
      Button.TextProperty,
      _viewModel.IsEditMode
          ? "Update Vegetable"
          : "Save Vegetable");
    }

    private async void OnSaveVegetableClicked(
        object sender, EventArgs e)
    {
        try
        {
            _viewModel.Name = NameEntry.Text?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(_viewModel.Name) ||
                _viewModel.Name.Length < 2)
            {
                await DisplayAlertAsync(
                    "Validation",
                    "Enter a vegetable name with at least 2 characters.",
                    "OK");
                return;
            }

            if (!decimal.TryParse(PriceEntry.Text, out var price) ||
                price <= 0)
            {
                await DisplayAlertAsync(
                    "Validation",
                    "Enter a valid price greater than zero.",
                    "OK");
                return;
            }

            if (!int.TryParse(QuantityEntry.Text, out var quantity) ||
                quantity < 0)
            {
                await DisplayAlertAsync(
                    "Validation",
                    "Enter a valid quantity.",
                    "OK");
                return;
            }

            if (_viewModel.SelectedCategory == null)
            {
                await DisplayAlertAsync(
                    "Validation",
                    "Please select a category.",
                    "OK");
                return;
            }

            _viewModel.Price = price;
            _viewModel.Quantity = quantity;

            _viewModel.Description = DescriptionEntry.Text?.Trim();
            _viewModel.Benefits = BenefitsEntry.Text?.Trim();
            _viewModel.Disadvantages = DisadvantagesEntry.Text?.Trim();
            _viewModel.NutritionalInfo = NutritionalInfoEntry.Text?.Trim();
            _viewModel.StorageTips = StorageTipsEntry.Text?.Trim();

            await _viewModel.OnSaveClicked();

            await DisplayAlertAsync(
                "Success",
                _viewModel.IsEditMode
                    ? "Vegetable updated successfully."
                    : "Vegetable added successfully.",
                "OK");

            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    private async void OnChooseImageClicked(
        object sender, EventArgs e)
    {
        try
        {
            await _viewModel.SelectAndUploadImageAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Image Upload Error",
                ex.Message,
                "OK");
        }
    }
}