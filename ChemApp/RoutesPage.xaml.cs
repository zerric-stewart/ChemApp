namespace ChemApp
{
    public partial class RoutesPage : ContentPage
    {
        private readonly RouteDatabase _routeDatabase;

        public RoutesPage(RouteDatabase routeDatabase)
        {
            InitializeComponent();
            _routeDatabase = routeDatabase;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            routesCollection.ItemsSource = await _routeDatabase.GetAllRoutesAsync();
        }

        private async void OnAddRouteClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(EditRoutePage));
        }

        private async void OnEditRouteClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is RouteModel route)
                await Shell.Current.GoToAsync($"{nameof(EditRoutePage)}?RouteId={route.Id}");
        }

        private async void OnViewRouteClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is RouteModel route)
                await Shell.Current.GoToAsync($"{nameof(RouteDetailPage)}?RouteId={route.Id}");
        }
    }
}
