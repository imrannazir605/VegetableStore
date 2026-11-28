using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace VegetableStore.Mobile.Services;

public class CatalogFilterService : INotifyPropertyChanged
{
    private string _searchText = string.Empty;
    private int? _selectedCategoryId;

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (_searchText == value)
                return;

            _searchText = value;
            OnPropertyChanged();
            FiltersChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public int? SelectedCategoryId
    {
        get => _selectedCategoryId;
        private set
        {
            if (_selectedCategoryId == value)
                return;

            _selectedCategoryId = value;
            OnPropertyChanged();
            FiltersChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public event EventHandler? FiltersChanged;

    public void SelectCategory(int? categoryId)
    {
        SelectedCategoryId = categoryId;
    }

    public void ClearFilters()
    {
        SearchText = string.Empty;
        SelectedCategoryId = null;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }
}
