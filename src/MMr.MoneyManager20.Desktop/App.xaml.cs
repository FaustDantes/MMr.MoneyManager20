using System.IO;
using System.Windows;
using MMr.MoneyManager20.Business;
using MMr.MoneyManager20.Data.Sqlite;

namespace MMr.MoneyManager20.Desktop;

/// <summary>
/// Composition root: the only place that knows about all layers.
/// It creates the SQLite repository, gives it to the service, and gives the service to the window.
/// </summary>
public partial class App : Application
{
    private async void OnStartup(object sender, StartupEventArgs e)
    {
        try
        {
            var dataFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "MMr.MoneyManager20");
            Directory.CreateDirectory(dataFolder);
            var connectionString = $"Data Source={Path.Combine(dataFolder, "moneymanager.db")}";

            var repository = new SqliteCategoryRepository(connectionString);
            await repository.EnsureCreatedAsync();

            var window = new MainWindow(new CategoryService(repository));
            window.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Startup failed", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown(1);
        }
    }
}
