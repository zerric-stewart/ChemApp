using System.Collections.ObjectModel;

namespace ChemApp;

public partial class LogViewerPage : ContentPage
{
    private readonly ChemicalLogDatabase _database;

    private List<ChemicalLog> allLogs = new();
    private ObservableCollection<ChemicalLog> filteredLogs = new();

    public LogViewerPage(ChemicalLogDatabase database)
    {
        InitializeComponent();
        _database = database;

        logListView.ItemsSource = filteredLogs;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        allLogs = await _database.GetLogsAsync();

        var customerNames = allLogs.Select(l => l.Name).Distinct().ToList();
        var previousSelection = customerPicker.SelectedItem?.ToString();
        customerPicker.ItemsSource = customerNames;

        // Re-apply filter if a customer was already selected
        if (previousSelection != null && customerNames.Contains(previousSelection))
        {
            customerPicker.SelectedItem = previousSelection;
            filteredLogs.Clear();
            foreach (var log in allLogs.Where(l => l.Name == previousSelection))
                filteredLogs.Add(log);
        }
    }

    private void OnCustomerSelected(object sender, EventArgs e)
    {
        var selectedName = customerPicker.SelectedItem?.ToString();
        if (string.IsNullOrWhiteSpace(selectedName))
            return;

        filteredLogs.Clear();

        foreach (var log in allLogs.Where(l => l.Name == selectedName))
            filteredLogs.Add(log);
    }

    private async void OnLogSelected(object sender, SelectionChangedEventArgs e)
    {
        var selectedLog = e.CurrentSelection.FirstOrDefault() as ChemicalLog;
        if (selectedLog == null) return;

        // Optionally navigate to an EditPage � or just repopulate fields
        await Shell.Current.GoToAsync(nameof(EditLogPage), true, new Dictionary<string, object>
        {
            { "Log", selectedLog }
        });


        // Deselect item
        logListView.SelectedItem = null;
    }

    private async void OnDeleteLog(object sender, EventArgs e)
    {
        if (sender is SwipeItem swipeItem && swipeItem.CommandParameter is ChemicalLog logToDelete)
        {
            bool confirm = await DisplayAlert("Delete Log", "Are you sure you want to delete this log?", "Yes", "No");
            if (!confirm) return;

            await _database.DeleteLogAsync(logToDelete);

            // Update local list
            allLogs.Remove(logToDelete);
            filteredLogs.Remove(logToDelete);
        }
    }

}
