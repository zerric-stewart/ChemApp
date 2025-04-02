namespace ChemApp
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
            dateLabel.Text = DateTime.Now.ToString("g");
        }

        private async void OnSubmitClicked(object sender, EventArgs e)
        {
            // Safety checks and parsing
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
                FilterAction = selectedFilter
            };

            // Simple confirmation for now
            string summary =
                $"Name: {log.Name}\n" +
                $"Date: {log.Date:g}\n\n" +
                $"Chlorine Reading: {log.Chlorine} ppm\n" +
                $"Chlorine Added: {log.ChlorineAdded} oz\n" +
                $"pH: {log.PH}\n" +
                $"Renew: {log.Renew} oz\n" +
                $"Spa Up: {log.SpaUp} oz\n" +
                $"Spa Down: {log.SpaDown} oz\n\n" +
                $"Foam Down: {(log.FoamDown ? "Yes" : "No")}\n" +
                $"Clarify: {(log.Clarify ? "Yes" : "No")}\n" +
                $"Metal Gon: {(log.MetalGon ? "Yes" : "No")}\n" +
                $"Added Water: {(log.AddedWater ? "Yes" : "No")}\n" +
                $"Filter Action: {log.FilterAction}";

            await DisplayAlert("Log Created", summary, "OK");

            // 🔜 Later: Send this log to your Web API using HttpClient
        }



    }

}
