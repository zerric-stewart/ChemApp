namespace ChemApp
{
    public partial class App : Application
    {
        private readonly SupabaseService _supabase;

        public App(SupabaseService supabase)
        {
            InitializeComponent();
            _supabase = supabase;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
            Routing.RegisterRoute(nameof(LogViewerPage), typeof(LogViewerPage));
            Routing.RegisterRoute(nameof(EditLogPage), typeof(EditLogPage));
            Routing.RegisterRoute(nameof(RouteDetailPage), typeof(RouteDetailPage));
            Routing.RegisterRoute(nameof(RouteStopDetailPage), typeof(RouteStopDetailPage));
            Routing.RegisterRoute(nameof(RouteChlorineLogPage), typeof(RouteChlorineLogPage));
            Routing.RegisterRoute(nameof(RouteSaltLogPage), typeof(RouteSaltLogPage));
            Routing.RegisterRoute(nameof(EditRoutePage), typeof(EditRoutePage));

            return new Window(new AppShell());
        }

        protected override async void OnStart()
        {
            base.OnStart();
            var restored = await _supabase.RestoreSessionAsync();
            if (restored)
                await Shell.Current.GoToAsync("//HomePage");
        }
    }
}
