using System.Linq;

namespace ChemApp
{
    public partial class MainPage : ContentPage
    {
        private readonly ChemicalLogDatabase _database;
        private readonly CustomerDirectory _customerDirectory;
        private readonly SupabaseService _supabase;

        public MainPage(ChemicalLogDatabase database, CustomerDirectory customerDirectory, SupabaseService supabase)
        {
            InitializeComponent();
            _database = database;
            _customerDirectory = customerDirectory;
            _supabase = supabase;
            dateLabel.Text = DateTime.Now.ToString("g");
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            RefreshCustomerPicker();
        }

        private void RefreshCustomerPicker()
        {
            var chlorineCustomers = _customerDirectory.Customers
                .Where(c => c.DataSheet == DataSheetTypes.Chlorine)
                .Select(c => c.Name)
                .ToList();

            namePicker.ItemsSource = chlorineCustomers;
        }


        private async void OnSubmitClicked(object sender, EventArgs e)
        {
            // Parse inputs safely
            double.TryParse(chlorineReadingEntry.Text, out double chlorineReading);
            double.TryParse(chlorineAddedEntry.Text, out double chlorineAdded);
            double.TryParse(phEntry.Text, out double ph);
            double.TryParse(renewEntry.Text, out double renew);
            double.TryParse(spaUpEntry.Text, out double spaUp);
            double.TryParse(spaDownEntry.Text, out double spaDown);

            var selectedName = namePicker.SelectedItem?.ToString() ?? "Unknown";
            var selectedFilter = filtersPicker.SelectedItem?.ToString() ?? "None";

            var log = new ChemicalLog
            {
                Name = selectedName,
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
                IsSynced = false // mark as unsynced for future sync attempt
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

            ClearForm();
        }

        private void ClearForm()
        {
            namePicker.SelectedIndex = -1;
            chlorineReadingEntry.Text = string.Empty;
            chlorineAddedEntry.Text = string.Empty;
            phEntry.Text = string.Empty;
            renewEntry.Text = string.Empty;
            spaUpEntry.Text = string.Empty;
            spaDownEntry.Text = string.Empty;
            foamDownSwitch.IsToggled = false;
            clarifySwitch.IsToggled = false;
            metalGonSwitch.IsToggled = false;
            addedWaterSwitch.IsToggled = false;
            notesEditor.Text = string.Empty;
            filtersPicker.SelectedIndex = -1;
        }




    }

}
