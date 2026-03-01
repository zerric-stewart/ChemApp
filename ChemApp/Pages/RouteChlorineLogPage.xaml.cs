namespace ChemApp
{
    [QueryProperty(nameof(CustomerName), "CustomerName")]
    [QueryProperty(nameof(RouteId), "RouteId")]
    public partial class RouteChlorineLogPage : ContentPage
    {
        private readonly ChemicalLogDatabase _database;
        private readonly SupabaseService _supabase;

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

        public RouteChlorineLogPage(ChemicalLogDatabase database, SupabaseService supabase)
        {
            InitializeComponent();
            _database = database;
            _supabase = supabase;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            customerNameLabel.Text = _customerName;
            dateLabel.Text = DateTime.Now.ToString("g");
            Title = _customerName;
        }

        private async void OnSubmitClicked(object sender, EventArgs e)
        {
            double.TryParse(chlorineReadingEntry.Text, out double chlorineReading);
            double.TryParse(chlorineAddedEntry.Text, out double chlorineAdded);
            double.TryParse(phEntry.Text, out double ph);
            double.TryParse(renewEntry.Text, out double renew);
            double.TryParse(spaUpEntry.Text, out double spaUp);
            double.TryParse(spaDownEntry.Text, out double spaDown);

            var selectedFilter = filtersPicker.SelectedItem?.ToString() ?? "None";

            var log = new ChemicalLog
            {
                Name = _customerName,
                Date = DateTime.Now,
                Notes = notesEditor.Text,
                Chlorine = chlorineReading,
                ChlorineAdded = chlorineAdded,
                PH = ph,
                Renew = renew,
                SpaUp = spaUp,
                SpaDown = spaDown,
                FoamDown = foamDownSwitch.IsToggled,
                Clarify = clarifySwitch.IsToggled,
                MetalGon = metalGonSwitch.IsToggled,
                AddedWater = addedWaterSwitch.IsToggled,
                FilterAction = selectedFilter,
                Technician = _supabase.CurrentUser,
                IsSynced = false
            };

            await _database.SaveLogAsync(log);

            var remoteId = await _supabase.InsertLogAsync(log);
            if (remoteId != null)
            {
                log.RemoteId = remoteId;
                log.IsSynced = true;
                await _database.UpdateLogAsync(log);
            }

            await DisplayAlert("Log Saved", "The chemical log has been saved.", "OK");

            await Shell.Current.GoToAsync("../..");
        }
    }
}
