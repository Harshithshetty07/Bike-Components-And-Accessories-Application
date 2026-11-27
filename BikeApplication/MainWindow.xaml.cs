using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

using BikeApplication.Services;

namespace BikeApplication;


public partial class MainWindow : Window
{
    private readonly ApiService _api = new();

    public MainWindow()
    {
        InitializeComponent();

        Loaded += async (_, _) => await LoadComponentsAsync();
        RefreshButton.Click += async (_, _) => await LoadComponentsAsync();
    }

    private async Task LoadComponentsAsync()
    {
        try
        {
            RefreshButton.IsEnabled = false;
            StatusText.Text = "Loading...";

            var components = await _api.GetComponentsAsync();

            for (int i = 0; i < components.Count; i++)
            {
                components[i].DisplayNumber = i + 1;
            }

            ComponentsList.ItemsSource = components;
            StatusText.Text = $"Showing {components.Count} components";
        } catch (Exception ex)
        {
            StatusText.Text = $"Could not load data: {ex.Message}";
        } finally
        {
            RefreshButton.IsEnabled = true;
        }
    }
}