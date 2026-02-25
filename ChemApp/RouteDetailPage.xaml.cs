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

        private int _routeId;
        public int RouteId
        {
            get => _routeId;
            set { _routeId = value; }
        }

        public RouteDetailPage(RouteDatabase routeDatabase, ChemicalLogDatabase logDatabase, CustomerDirectory customerDirectory)
        {
            InitializeComponent();
            _routeDatabase = routeDatabase;
            _logDatabase = logDatabase;
            _customerDirectory = customerDirectory;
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

            routeNameLabel.Text = route.Name;
            routeDayLabel.Text = route.DayOfWeek;
            Title = route.Name;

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
    }
}
