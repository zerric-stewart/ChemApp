namespace ChemApp
{
    [QueryProperty(nameof(CustomerName), "CustomerName")]
    [QueryProperty(nameof(RouteId), "RouteId")]
    public partial class RouteStopDetailPage : ContentPage
    {
        private readonly CustomerDirectory _customerDirectory;
        private CustomerProfile? _profile;

        private string _customerName = string.Empty;
        public string CustomerName
        {
            get => _customerName;
            set { _customerName = Uri.UnescapeDataString(value ?? string.Empty); }
        }

        private int _routeId;
        public int RouteId
        {
            get => _routeId;
            set { _routeId = value; }
        }

        public RouteStopDetailPage(CustomerDirectory customerDirectory)
        {
            InitializeComponent();
            _customerDirectory = customerDirectory;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            _profile = _customerDirectory.Customers.FirstOrDefault(c => c.Name == _customerName);
            if (_profile == null) return;

            Title = _profile.Name;
            customerNameLabel.Text = _profile.Name;
            servicePlanLabel.Text = _profile.ServicePlan;
            locationLabel.Text = _profile.Location;
            contactLabel.Text = _profile.Contact;
            phoneLabel.Text = _profile.Phone;
            notesLabel.Text = string.IsNullOrWhiteSpace(_profile.Notes) ? "None" : _profile.Notes;
            dataSheetLabel.Text = _profile.DataSheet;
        }

        private async void OnStartLogClicked(object sender, EventArgs e)
        {
            if (_profile == null) return;

            var encodedName = Uri.EscapeDataString(_customerName);
            if (_profile.DataSheet == DataSheetTypes.SaltSystem)
                await Shell.Current.GoToAsync($"{nameof(RouteSaltLogPage)}?CustomerName={encodedName}&RouteId={_routeId}");
            else
                await Shell.Current.GoToAsync($"{nameof(RouteChlorineLogPage)}?CustomerName={encodedName}&RouteId={_routeId}");
        }
    }
}
