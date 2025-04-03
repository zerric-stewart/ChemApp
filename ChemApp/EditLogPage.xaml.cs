using Microsoft.Maui.Storage;

namespace ChemApp;

[QueryProperty(nameof(Log), "Log")]
public partial class EditLogPage : ContentPage
{
    private readonly ChemicalLogDatabase _database;
    private ChemicalLog _log;

    public ChemicalLog Log
    {
        get => _log;
        set
        {
            _log = value;
            if (_log != null)
            {
                nameEntry.Text = _log.Name;
                chlorineEntry.Text = _log.Chlorine.ToString();
                chlorineAddedEntry.Text = _log.ChlorineAdded.ToString();
                phEntry.Text = _log.PH.ToString();
                renewEntry.Text = _log.Renew.ToString();
                spaUpEntry.Text = _log.SpaUp.ToString();
                spaDownEntry.Text = _log.SpaDown.ToString();
                foamDownSwitch.IsToggled = _log.FoamDown;
                clarifySwitch.IsToggled = _log.Clarify;
                metalGonSwitch.IsToggled = _log.MetalGon;
                addedWaterSwitch.IsToggled = _log.AddedWater;
                filterPicker.SelectedItem = _log.FilterAction;
            }
        }
    }


    public EditLogPage(ChemicalLogDatabase database, ChemicalLog log)
    {
        InitializeComponent();
        _database = database;
        _log = log;

        // Pre-fill the form
        nameEntry.Text = log.Name;
        chlorineEntry.Text = log.Chlorine.ToString();
        chlorineAddedEntry.Text = log.ChlorineAdded.ToString();
        phEntry.Text = log.PH.ToString();
        renewEntry.Text = log.Renew.ToString();
        spaUpEntry.Text = log.SpaUp.ToString();
        spaDownEntry.Text = log.SpaDown.ToString();
        foamDownSwitch.IsToggled = log.FoamDown;
        clarifySwitch.IsToggled = log.Clarify;
        metalGonSwitch.IsToggled = log.MetalGon;
        addedWaterSwitch.IsToggled = log.AddedWater;
        filterPicker.SelectedItem = log.FilterAction;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        // Update log from UI values
        _log.Name = nameEntry.Text;
        if (double.TryParse(chlorineEntry.Text, out var chlorine))
            _log.Chlorine = chlorine;

        if (double.TryParse(chlorineAddedEntry.Text, out var chlorineAdded))
            _log.ChlorineAdded = chlorineAdded;

        if (double.TryParse(phEntry.Text, out var ph))
            _log.PH = ph;

        if (double.TryParse(renewEntry.Text, out var renew))
            _log.Renew = renew;

        if (double.TryParse(spaUpEntry.Text, out var spaUp))
            _log.SpaUp = spaUp;

        if (double.TryParse(spaDownEntry.Text, out var spaDown))
            _log.SpaDown = spaDown;

        _log.FoamDown = foamDownSwitch.IsToggled;
        _log.Clarify = clarifySwitch.IsToggled;
        _log.MetalGon = metalGonSwitch.IsToggled;
        _log.AddedWater = addedWaterSwitch.IsToggled;
        _log.FilterAction = filterPicker.SelectedItem?.ToString() ?? "";

        await _database.UpdateLogAsync(_log);

        await DisplayAlert("Success", "Log updated successfully!", "OK");
        await Shell.Current.GoToAsync(".."); // Go back
    }
}