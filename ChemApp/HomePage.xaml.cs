namespace ChemApp;

public partial class HomePage : ContentPage
{
    public HomePage()
    {
        InitializeComponent();
    }

    private Task NavigateToAsync(string route) => Shell.Current.GoToAsync($"//{route}");

    private void OnNavigateToMaintenance(object sender, EventArgs e) => _ = NavigateToAsync(nameof(MainPage));

    private void OnNavigateToCustomers(object sender, EventArgs e) => _ = NavigateToAsync(nameof(CustomersPage));

    private void OnNavigateToLogs(object sender, EventArgs e) => _ = NavigateToAsync(nameof(LogViewerPage));

    private void OnNavigateToRoutes(object sender, EventArgs e) => _ = NavigateToAsync(nameof(RoutesPage));
}
