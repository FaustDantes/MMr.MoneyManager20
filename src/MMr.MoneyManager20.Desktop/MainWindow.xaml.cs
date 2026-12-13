using System.Windows;
using MMr.MoneyManager20.Business;

namespace MMr.MoneyManager20.Desktop;

/// <summary>
/// Minimal code-behind to prove the layers connect. Replace with MVVM
/// (for example CommunityToolkit.Mvvm) once the UI grows.
/// </summary>
public partial class MainWindow : Window
{
    private readonly CategoryService _categoryService;

    public MainWindow(CategoryService categoryService)
    {
        _categoryService = categoryService;
        InitializeComponent();
        Loaded += async (_, _) => await RefreshAsync();
    }

    private async void AddCategory_Click(object sender, RoutedEventArgs e)
    {
        ErrorText.Text = string.Empty;
        try
        {
            await _categoryService.CreateCategoryAsync(NameBox.Text);
            NameBox.Clear();
            await RefreshAsync();
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            ErrorText.Text = ex.Message;
        }
    }

    private async Task RefreshAsync()
        => CategoryList.ItemsSource = await _categoryService.GetCategoriesAsync();
}
