using System.Collections.ObjectModel;

namespace ChemApp;

public partial class LogViewerPage : ContentPage
{
    // Simulated database
    private List<ChemicalLog> allLogs = new();
    private ObservableCollection<ChemicalLog> filteredLogs = new();

    public LogViewerPage()
    {
        InitializeComponent();

        // Simulated data
        allLogs = new List<ChemicalLog>
        {
            new ChemicalLog { Name = "Johnson Pool", Date = DateTime.Now.AddDays(-1), Chlorine = 3.2, PH = 7.4, FilterAction = "Cleaned" },
            new ChemicalLog { Name = "Johnson Pool", Date = DateTime.Now.AddDays(-2), Chlorine = 2.8, PH = 7.5, FilterAction = "Rinsed" },
            new ChemicalLog { Name = "Smith Spa", Date = DateTime.Now.AddDays(-1), Chlorine = 4.1, PH = 7.6, FilterAction = "Replaced" }
        };

        // Populate customer list
        var customerNames = allLogs.Select(l => l.Name).Distinct().ToList();
        customerPicker.ItemsSource = customerNames;

        // Bind log list
        logListView.ItemsSource = filteredLogs;
    }

    private void OnCustomerSelected(object sender, EventArgs e)
    {
        var selectedName = customerPicker.SelectedItem?.ToString();
        if (selectedName == null)
            return;

        filteredLogs.Clear();
        foreach (var log in allLogs.Where(l => l.Name == selectedName))
        {
            filteredLogs.Add(log);
        }
    }
}
