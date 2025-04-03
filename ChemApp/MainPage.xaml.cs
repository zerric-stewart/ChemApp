//using CloudKit;

namespace ChemApp
{
    public partial class MainPage : ContentPage
    {
        int count = 0;
        private readonly ChemicalLogDatabase _database;


        public MainPage(ChemicalLogDatabase database)
        {
            InitializeComponent();
            _database = database;
            dateLabel.Text = DateTime.Now.ToString("g");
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
                IsSynced = false // mark as unsynced for future sync attempt
            };

            await _database.SaveLogAsync(log);

            await DisplayAlert("Log Saved", "The chemical log has been saved locally.", "OK");

            // Optional: clear the form here
        }




    }

}
