namespace ChemApp
{
    public partial class RoutesPage : ContentPage
    {
        private readonly RouteDatabase _routeDatabase;
        private readonly SupabaseService _supabase;

        public RoutesPage(RouteDatabase routeDatabase, SupabaseService supabase)
        {
            InitializeComponent();
            _routeDatabase = routeDatabase;
            _supabase = supabase;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _supabase.SyncRoutesFromSupabaseAsync(_routeDatabase);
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
