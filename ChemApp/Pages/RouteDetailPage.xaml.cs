namespace ChemApp
{
    public class RouteStopViewModel
    {
        public string CustomerName { get; set; } = string.Empty;
        public string ServicePlan { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
        public int RouteId { get; set; }
    }

    [QueryProperty(nameof(RouteId), "RouteId")]
    public partial class RouteDetailPage : ContentPage
    {
        private readonly RouteDatabase _routeDatabase;
        private readonly ChemicalLogDatabase _logDatabase;
        private readonly CustomerDirectory _customerDirectory;
        private readonly SupabaseService _supabase;

        private int _routeId;
        private string? _routeRemoteId;

        public int RouteId
        {
            get => _routeId;
            set { _routeId = value; }
        }

        public RouteDetailPage(RouteDatabase routeDatabase, ChemicalLogDatabase logDatabase, CustomerDirectory customerDirectory, SupabaseService supabase)
        {
            InitializeComponent();
            _routeDatabase = routeDatabase;
            _logDatabase = logDatabase;
            _customerDirectory = customerDirectory;
            _supabase = supabase;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadAsync();
        }

        private async Task LoadAsync()
        {
            var routes = await _routeDatabase.GetAllRoutesAsync();
            var route = routes.FirstOrDefault(r => r.Id == _routeId);
            if (route == null) return;

            _routeRemoteId = route.RemoteId;
            routeNameLabel.Text = route.Name;
            routeDayLabel.Text = route.DayOfWeek;
            Title = route.Name;

            // Update mark-complete button based on whether route is completed today
            if (!string.IsNullOrEmpty(_routeRemoteId))
            {
                var todayCompletion = await _routeDatabase.GetCompletionForTodayAsync(_routeRemoteId);
                markCompleteButton.Text = todayCompletion != null ? "Completed Today ✓" : "Mark Complete Today";
                markCompleteButton.IsEnabled = todayCompletion == null;
            }
            else
            {
                markCompleteButton.IsEnabled = false;
                markCompleteButton.Text = "Not synced yet";
            }

            var stops = await _routeDatabase.GetStopsForRouteAsync(_routeId);

            var today = DateTime.Today;
            var allLogs = await _logDatabase.GetLogsAsync();
            var todayLogs = allLogs.Where(l => l.Date.Date == today);
            var completedCustomers = todayLogs.Select(l => l.Name).ToHashSet();

            var viewModels = stops.Select(s =>
            {
                var profile = _customerDirectory.Customers.FirstOrDefault(c => c.Name == s.CustomerName);
                return new RouteStopViewModel
                {
                    CustomerName = s.CustomerName,
                    ServicePlan = profile?.ServicePlan ?? string.Empty,
                    IsCompleted = completedCustomers.Contains(s.CustomerName),
                    RouteId = _routeId
                };
            }).ToList();

            stopsCollection.ItemsSource = viewModels;
        }

        private async void OnStopTapped(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is RouteStopViewModel vm)
            {
                var encodedName = Uri.EscapeDataString(vm.CustomerName);
                await Shell.Current.GoToAsync($"{nameof(RouteStopDetailPage)}?CustomerName={encodedName}&RouteId={_routeId}");
            }
        }

        private async void OnEditRouteClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync($"{nameof(EditRoutePage)}?RouteId={_routeId}");
        }

        private async void OnMarkCompleteClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_routeRemoteId)) return;

            var completion = new RouteCompletion
            {
                RouteRemoteId = _routeRemoteId,
                CompletedDate = DateTime.Today,
                Technician = _supabase.CurrentUser,
                IsSynced = false
            };

            await _routeDatabase.SaveCompletionAsync(completion);

            var remoteId = await _supabase.InsertRouteCompletionAsync(completion);
            if (remoteId != null)
            {
                completion.RemoteId = remoteId;
                completion.IsSynced = true;
                await _routeDatabase.UpdateCompletionAsync(completion);
            }

            markCompleteButton.Text = "Completed Today ✓";
            markCompleteButton.IsEnabled = false;
        }

        private async void OnViewHistoryClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_routeRemoteId)) return;
            var encodedRemoteId = Uri.EscapeDataString(_routeRemoteId);
            var encodedName = Uri.EscapeDataString(routeNameLabel.Text ?? string.Empty);
            await Shell.Current.GoToAsync(
                $"{nameof(RouteHistoryPage)}?RouteRemoteId={encodedRemoteId}&RouteName={encodedName}");
        }
    }
}
