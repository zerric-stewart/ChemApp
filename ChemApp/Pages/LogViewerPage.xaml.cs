using System.Collections.ObjectModel;

namespace ChemApp;

public partial class LogViewerPage : ContentPage
{
    private readonly ChemicalLogDatabase _database;
    private readonly CustomerDirectory _customerDirectory;

    private List<ChemicalLog> _allLogs = new();
    private readonly ObservableCollection<ChemicalLog> _filteredLogs = new();

    public LogViewerPage(ChemicalLogDatabase database, CustomerDirectory customerDirectory)
    {
        InitializeComponent();
        _database = database;
        _customerDirectory = customerDirectory;
        logListView.ItemsSource = _filteredLogs;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        _allLogs = await _database.GetLogsAsync();

        var previousSelection = customerPicker.SelectedItem?.ToString();

        customerPicker.ItemsSource = _customerDirectory.Customers
            .Select(c => c.Name)
            .OrderBy(n => n)
            .ToList();

        if (previousSelection != null)
        {
            customerPicker.SelectedItem = previousSelection;
            ApplyFilter(previousSelection);
        }
    }

    private void OnCustomerSelected(object sender, EventArgs e)
    {
        var name = customerPicker.SelectedItem?.ToString();
        if (string.IsNullOrEmpty(name)) return;
        ApplyFilter(name);
    }

    private void ApplyFilter(string customerName)
    {
        _filteredLogs.Clear();
        foreach (var log in _allLogs.Where(l => l.Name == customerName))
            _filteredLogs.Add(log);

        var profile = _customerDirectory.Customers.FirstOrDefault(c => c.Name == customerName);
        if (profile != null)
        {
            customerNameLabel.Text = profile.Name;
            customerPlanLabel.Text = profile.ServicePlan;
            customerLocationLabel.Text = profile.Location;
            logCountLabel.Text = $"{_filteredLogs.Count} log{(_filteredLogs.Count == 1 ? "" : "s")}";
            customerInfoFrame.IsVisible = true;
        }
    }

    private async void OnLogSelected(object sender, SelectionChangedEventArgs e)
    {
        var selectedLog = e.CurrentSelection.FirstOrDefault() as ChemicalLog;
        if (selectedLog == null) return;

        await Shell.Current.GoToAsync(nameof(EditLogPage), true, new Dictionary<string, object>
        {
            { "Log", selectedLog }
        });

        logListView.SelectedItem = null;
    }

    private async void OnDeleteLog(object sender, EventArgs e)
    {
        if (sender is SwipeItem swipeItem && swipeItem.CommandParameter is ChemicalLog logToDelete)
        {
            bool confirm = await DisplayAlert("Delete Log", "Are you sure you want to delete this log?", "Yes", "No");
            if (!confirm) return;

            await _database.DeleteLogAsync(logToDelete);
            _allLogs.Remove(logToDelete);
            _filteredLogs.Remove(logToDelete);
            logCountLabel.Text = $"{_filteredLogs.Count} log{(_filteredLogs.Count == 1 ? "" : "s")}";
        }
    }
}
