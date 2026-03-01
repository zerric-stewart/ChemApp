namespace ChemApp
{
    [QueryProperty(nameof(RouteRemoteId), "RouteRemoteId")]
    [QueryProperty(nameof(RouteName), "RouteName")]
    public partial class RouteHistoryPage : ContentPage
    {
        private readonly RouteDatabase _routeDatabase;
        private readonly SupabaseService _supabase;

        private string _routeRemoteId = string.Empty;
        public string RouteRemoteId
        {
            get => _routeRemoteId;
            set { _routeRemoteId = Uri.UnescapeDataString(value ?? string.Empty); }
        }

        private string _routeName = string.Empty;
        public string RouteName
        {
            get => _routeName;
            set { _routeName = Uri.UnescapeDataString(value ?? string.Empty); }
        }

        public RouteHistoryPage(RouteDatabase routeDatabase, SupabaseService supabase)
        {
            InitializeComponent();
            _routeDatabase = routeDatabase;
            _supabase = supabase;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            routeNameLabel.Text = _routeName;
            Title = _routeName;
            await LoadAsync();
        }

        private async Task LoadAsync()
        {
            if (string.IsNullOrEmpty(_routeRemoteId)) return;

            // Sync from Supabase then show from local
            var remoteCompletions = await _supabase.GetRouteCompletionsAsync(_routeRemoteId);
            var localCompletions = await _routeDatabase.GetCompletionsForRouteAsync(_routeRemoteId);
            var localDates = localCompletions.Select(c => c.CompletedDate.Date).ToHashSet();

            foreach (var rc in remoteCompletions)
            {
                if (!localDates.Contains(rc.CompletedDate.Date))
                    await _routeDatabase.SaveCompletionAsync(rc);
            }

            historyCollection.ItemsSource = await _routeDatabase.GetCompletionsForRouteAsync(_routeRemoteId);
        }
    }
}
