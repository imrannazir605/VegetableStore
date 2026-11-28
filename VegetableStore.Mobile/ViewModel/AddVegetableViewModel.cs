using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using VegetableStore.Mobile.Models;
using VegetableStore.Mobile.Services;

namespace VegetableStore.Mobile.ViewModels;

public class AddVegetableViewModel : INotifyPropertyChanged
{
    private readonly VegetableApiService _apiService;

    public AddVegetableViewModel(VegetableApiService apiService)
    {
        _apiService = apiService;
        Categories = new ObservableCollection<Category>();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }

    // Null means Add mode; a value means Edit mode.
    public int? VegetableId { get; set; }

    public bool IsEditMode => VegetableId.HasValue;

    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal Quantity { get; set; }

    public string? ImageUrl { get; set; }
    public string? Description { get; set; }
    public string? Benefits { get; set; }
    public string? Disadvantages { get; set; }
    public string? NutritionalInfo { get; set; }
    public string? StorageTips { get; set; }

    private ImageSource? _selectedImage;

    public ImageSource? SelectedImage
    {
        get => _selectedImage;
        set
        {
            if (_selectedImage == value)
                return;

            _selectedImage = value;
            OnPropertyChanged();
        }
    }

    private string _imageStatus = "No image selected";

    public string ImageStatus
    {
        get => _imageStatus;
        set
        {
            if (_imageStatus == value)
                return;

            _imageStatus = value;
            OnPropertyChanged();
        }
    }

    public ObservableCollection<Category> Categories { get; }

    public Category? SelectedCategory { get; set; }

    // Load categories from API
    public async Task LoadCategoriesAsync()
    {
        var categories = await _apiService.GetCategoriesAsync();

        Categories.Clear();

        foreach (var category in categories)
        {
            Categories.Add(category);
        }
    }

    // Create or update vegetable
    public async Task OnSaveClicked()
    {
        if (SelectedCategory == null)
            throw new InvalidOperationException(
                "Please select a category.");

        if (IsEditMode)
        {
            await _apiService.UpdateVegetableAsync(
                VegetableId!.Value,
                Name,
                Price,
                Quantity,
                SelectedCategory.Id,
                ImageUrl,
                Description,
                Benefits,
                Disadvantages,
                NutritionalInfo,
                StorageTips);
        }
        else
        {
            await _apiService.CreateVegetableAsync(
                Name,
                Price,
                Quantity,
                SelectedCategory.Id,
                ImageUrl,
                Description,
                Benefits,
                Disadvantages,
                NutritionalInfo,
                StorageTips);
        }
    }

    // Select and upload vegetable image
    public async Task SelectAndUploadImageAsync()
    {
        try
        {
            var imageFile = await FilePicker.Default.PickAsync(
                new PickOptions
                {
                    PickerTitle = "Select vegetable image",
                    FileTypes = FilePickerFileType.Images
                });

            if (imageFile == null)
                return;

            SelectedImage = ImageSource.FromFile(imageFile.FullPath);

            ImageStatus = "Uploading image...";

            ImageUrl = await _apiService.UploadImageAsync(imageFile);

            ImageStatus = "Image uploaded successfully!";
        }
        catch (Exception ex)
        {
            ImageStatus = $"Upload failed: {ex.Message}";
            throw;
        }
    }
}