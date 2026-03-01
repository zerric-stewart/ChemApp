namespace ChemApp;

public partial class SaltSystemPage : ContentPage
{
    private readonly ChemicalLogDatabase _database;
    private readonly CustomerDirectory _customerDirectory;
    private readonly SupabaseService _supabase;

    public SaltSystemPage(ChemicalLogDatabase database, CustomerDirectory customerDirectory, SupabaseService supabase)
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

        await DisplayAlert("Log Saved", "The salt system log has been saved.", "OK");

        ClearForm();
    }

    private void ClearForm()
    {
        namePicker.SelectedIndex = -1;
        notesEditor.Text = string.Empty;
        bleachEntry.Text = string.Empty;
        saltEntry.Text = string.Empty;
        chlorineReadingEntry.Text = string.Empty;
        spaUpEntry.Text = string.Empty;
        spaDownEntry.Text = string.Empty;
        foamDownSwitch.IsToggled = false;
        clarifySwitch.IsToggled = false;
        metalGonSwitch.IsToggled = false;
        addedWaterSwitch.IsToggled = false;
        filtersPicker.SelectedIndex = -1;
    }
}
