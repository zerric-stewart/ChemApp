namespace ChemApp;

public partial class HomePage : ContentPage
{
    private readonly SupabaseService _supabase;
    private readonly ChemicalLogDatabase _database;
    private readonly CustomerDirectory _customerDirectory;

    public HomePage(SupabaseService supabase, ChemicalLogDatabase database, CustomerDirectory customerDirectory)
    {
        InitializeComponent();
        _supabase = supabase;
        _database = database;
        _customerDirectory = customerDirectory;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _ = _supabase.SyncPendingLogsAsync(_database);
        _ = _customerDirectory.LoadAsync(_supabase);
    }

    private async void OnSignOutClicked(object sender, EventArgs e)
    {
        await _supabase.SignOutAsync();
        await Shell.Current.GoToAsync("//LoginPage");
    }

    private Task NavigateToAsync(string route) => Shell.Current.GoToAsync($"//{route}");

    private void OnNavigateToMaintenance(object sender, EventArgs e) => _ = NavigateToAsync(nameof(MainPage));

    private void OnNavigateToCustomers(object sender, EventArgs e) => _ = NavigateToAsync(nameof(CustomersPage));

    private void OnNavigateToLogs(object sender, EventArgs e) => _ = NavigateToAsync(nameof(LogViewerPage));

    private void OnNavigateToRoutes(object sender, EventArgs e) => _ = NavigateToAsync(nameof(RoutesPage));
}
