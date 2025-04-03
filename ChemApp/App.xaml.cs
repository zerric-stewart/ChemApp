namespace ChemApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
            Routing.RegisterRoute(nameof(LogViewerPage), typeof(LogViewerPage));
            Routing.RegisterRoute(nameof(EditLogPage), typeof(EditLogPage));

            return new Window(new AppShell());
        }


    }
}
