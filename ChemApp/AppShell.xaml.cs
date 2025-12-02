namespace ChemApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(EditLogPage), typeof(EditLogPage));
            Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
            Routing.RegisterRoute(nameof(SaltSystemPage), typeof(SaltSystemPage));
            Routing.RegisterRoute(nameof(LogViewerPage), typeof(LogViewerPage));
            Routing.RegisterRoute(nameof(CustomersPage), typeof(CustomersPage));
            Routing.RegisterRoute(nameof(HomePage), typeof(HomePage));
        }
    }
}
