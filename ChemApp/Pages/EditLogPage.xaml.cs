namespace ChemApp;

[QueryProperty(nameof(Log), "Log")]
public partial class EditLogPage : ContentPage
{
    private readonly ChemicalLogDatabase _database;
    private readonly SupabaseService _supabase;
    private ChemicalLog? _log;

    public ChemicalLog? Log
    {
        get => _log;
        set
        {
            _log = value;
            if (_log != null)
            {
                nameEntry.Text = _log.Name;
                notesEditor.Text = _log.Notes;
                bleachEntry.Text = _log.Bleach.ToString();
                saltEntry.Text = _log.Salt.ToString();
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

    public EditLogPage(ChemicalLogDatabase database, SupabaseService supabase)
    {
        InitializeComponent();
        _database = database;
        _supabase = supabase;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (_log == null) return;

        _log.Name = nameEntry.Text;
        _log.Notes = notesEditor.Text;
        if (double.TryParse(bleachEntry.Text, out var bleach))
            _log.Bleach = bleach;
        if (double.TryParse(saltEntry.Text, out var salt))
            _log.Salt = salt;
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
        _log.Technician ??= _supabase.CurrentUser;

        await _database.UpdateLogAsync(_log);

        if (_log.IsSynced && !string.IsNullOrEmpty(_log.RemoteId))
            await _supabase.UpdateLogAsync(_log);
        else
        {
            var remoteId = await _supabase.InsertLogAsync(_log);
            if (remoteId != null)
            {
                _log.RemoteId = remoteId;
                _log.IsSynced = true;
                await _database.UpdateLogAsync(_log);
            }
        }

        await DisplayAlert("Success", "Log updated successfully!", "OK");
        await Shell.Current.GoToAsync("..");
    }
}
