using System.Collections.ObjectModel;

namespace ChemApp;

public partial class LogViewerPage : ContentPage
{
    private readonly ChemicalLogDatabase _database;
    private readonly CustomerDirectory _customerDirectory;
    private readonly SupabaseService _supabase;

    private readonly ObservableCollection<ChemicalLog> _filteredLogs = new();

    public LogViewerPage(ChemicalLogDatabase database, CustomerDirectory customerDirectory, SupabaseService supabase)
    {
        InitializeComponent();
        _database = database;
        _customerDirectory = customerDirectory;
        _supabase = supabase;
        logListView.ItemsSource = _filteredLogs;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        var previousSelection = customerPicker.SelectedItem?.ToString();

        customerPicker.ItemsSource = _customerDirectory.Customers
            .Select(c => c.Name)
            .OrderBy(n => n)
            .ToList();

        if (previousSelection != null)
            customerPicker.SelectedItem = previousSelection;
    }

    private void OnCustomerSelected(object sender, EventArgs e)
    {
        var name = customerPicker.SelectedItem?.ToString();
        if (string.IsNullOrEmpty(name)) return;
        _ = LoadLogsForCustomerAsync(name);
    }

    private async Task LoadLogsForCustomerAsync(string customerName)
    {
        // Fetch from Supabase and cache any logs not yet stored locally
        var remoteLogs = await _supabase.GetLogsForCustomerAsync(customerName);
        foreach (var remote in remoteLogs)
        {
            if (string.IsNullOrEmpty(remote.RemoteId)) continue;
            var existing = await _database.GetLogByRemoteIdAsync(remote.RemoteId);
            if (existing == null)
                await _database.SaveLogAsync(remote);
        }

        // Read from local DB — now contains logs from all devices
        var logs = await _database.GetLogsForCustomerAsync(customerName);

        _filteredLogs.Clear();
        foreach (var log in logs)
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
            _filteredLogs.Remove(logToDelete);
            logCountLabel.Text = $"{_filteredLogs.Count} log{(_filteredLogs.Count == 1 ? "" : "s")}";
        }
    }
}
