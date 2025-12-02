using System.Linq;

namespace ChemApp;

public partial class SaltSystemPage : ContentPage
{
    private readonly ChemicalLogDatabase _database;
    private readonly CustomerDirectory _customerDirectory;

    public SaltSystemPage(ChemicalLogDatabase database, CustomerDirectory customerDirectory)
    {
        InitializeComponent();
        _database = database;
        _customerDirectory = customerDirectory;
        dateLabel.Text = DateTime.Now.ToString("g");
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        RefreshCustomerPicker();
    }

    void RefreshCustomerPicker()
    {
        var saltCustomers = _customerDirectory.Customers
            .Where(c => c.DataSheet == DataSheetTypes.SaltSystem)
            .Select(c => c.Name)
            .ToList();

        namePicker.ItemsSource = saltCustomers;
    }

    private async void OnSubmitClicked(object sender, EventArgs e)
    {
        double.TryParse(bleachEntry.Text, out double bleach);
        double.TryParse(saltEntry.Text, out double salt);
        double.TryParse(chlorineReadingEntry.Text, out double chlorineReading);
        double.TryParse(spaUpEntry.Text, out double spaUp);
        double.TryParse(spaDownEntry.Text, out double spaDown);

        var selectedName = namePicker.SelectedItem?.ToString() ?? "Unknown";
        var selectedFilter = filtersPicker.SelectedItem?.ToString() ?? "None";

        var log = new ChemicalLog
        {
            Name = selectedName,
            Date = DateTime.Now,
            Notes = notesEditor.Text,
            Bleach = bleach,
            Salt = salt,
            Chlorine = chlorineReading,
            SpaUp = spaUp,
            SpaDown = spaDown,
            FoamDown = foamDownSwitch.IsToggled,
            Clarify = clarifySwitch.IsToggled,
            MetalGon = metalGonSwitch.IsToggled,
            AddedWater = addedWaterSwitch.IsToggled,
            FilterAction = selectedFilter,
            IsSynced = false
        };

        await _database.SaveLogAsync(log);
        await DisplayAlert("Log Saved", "The salt system log has been saved locally.", "OK");
    }
}
