
using VegetableStore.Mobile.Services;
using VegetableStore.Mobile.ViewModels;

namespace VegetableStore.Mobile.Views;

public partial class StoreHeader : ContentView
{
    private string? _selectedCategory;

    private readonly VegetableApiService _vegetableApiService;

    public event EventHandler<string>? SearchRequested;

    public event EventHandler<CategoryNavigationEventArgs>?
        CategorySelected;

    public event EventHandler? WishlistClicked;

    public StoreHeader(
        CartService cartService,
        VegetableApiService vegetableApiService)
    {
        InitializeComponent();

        _vegetableApiService = vegetableApiService;

        BindingContext = new StoreHeaderViewModel(cartService);

        LoadCategoriesAsync();
    }

    // Load categories from the SQL Server database through the API.
    private async void LoadCategoriesAsync()
    {
        try
        {
            CategoryContainer.Children.Clear();

            var categories =
                await _vegetableApiService.GetCategoriesAsync();

            foreach (var category in categories)
            {
                var button = new Button
                {
                    Text = category.Name,
                    FontSize = 13,
                    FontAttributes = FontAttributes.Bold,
                    TextColor = Color.FromArgb("#176B43"),
                    BackgroundColor = Colors.Transparent,
                    Padding = new Thickness(10, 5)
                };

                button.Clicked += (_, _) =>
                    SelectCategory(category.Id, category.Name);

                var pointer = new PointerGestureRecognizer();

                pointer.PointerEntered += (_, _) =>
                    SelectCategory(category.Id, category.Name);

                button.GestureRecognizers.Add(pointer);

                CategoryContainer.Children.Add(button);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Header categories loading failed: {ex}");

            CategoryContainer.Children.Clear();

            CategoryContainer.Children.Add(new Label
            {
                Text = "Unable to load categories",
                TextColor = Colors.Red,
                FontSize = 12,
                VerticalOptions = LayoutOptions.Center
            });
        }
    }

    private void SelectCategory(int categoryId, string categoryName)
    {
        if (_selectedCategory == categoryName &&
            DropdownPanel.IsVisible)
        {
            DropdownPanel.IsVisible = false;
            _selectedCategory = null;
            return;
        }

        _selectedCategory = categoryName;

        DropdownTitle.Text = categoryName;

        SubcategoryContainer.Children.Clear();

        var button = new Button
        {
            Text = $"View all {categoryName}",
            FontSize = 13,
            TextColor = Color.FromArgb("#176B43"),
            BackgroundColor = Color.FromArgb("#F0F5F1"),
            CornerRadius = 18,
            Padding = new Thickness(12, 7),
            Margin = new Thickness(3)
        };

        button.Clicked += (_, _) =>
        {
            DropdownPanel.IsVisible = false;

            CategorySelected?.Invoke(
                this,
                new CategoryNavigationEventArgs(
                    categoryId,
                    categoryName));
        };

        SubcategoryContainer.Children.Add(button);

        DropdownPanel.IsVisible = true;
    }

    private void OnWishlistClicked(object sender, EventArgs e)
    {
        WishlistClicked?.Invoke(this, EventArgs.Empty);
    }

    private async void OnCartClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//cart");
    }

    private async void OnAccountClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(Pages.LoginPage));
    }

    private void OnSearchTextChanged(
        object sender,
        TextChangedEventArgs e)
    {
        SearchRequested?.Invoke(
            this,
            e.NewTextValue ?? string.Empty);
    }

    private void OnSearchClicked(object sender, EventArgs e)
    {
        SearchRequested?.Invoke(
            this,
            SearchEntry.Text ?? string.Empty);
    }
}

public class CategoryNavigationEventArgs : EventArgs
{
    public int CategoryId { get; }

    public string Category { get; }

    public CategoryNavigationEventArgs(
        int categoryId,
        string category)
    {
        CategoryId = categoryId;
        Category = category;
    }
}
