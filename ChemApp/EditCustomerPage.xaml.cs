namespace ChemApp;

public partial class EditCustomerPage : ContentPage
{
    private readonly SupabaseService _supabase;
    private readonly CustomerDirectory _customerDirectory;
    private CustomerProfile? _editing;

    public EditCustomerPage(SupabaseService supabase, CustomerDirectory customerDirectory)
    {
        InitializeComponent();
        _supabase = supabase;
        _customerDirectory = customerDirectory;

        dataSheetPicker.ItemsSource = DataSheetTypes.All.ToList();
        dataSheetPicker.SelectedItem = DataSheetTypes.Chlorine;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        _editing = _customerDirectory.SelectedCustomer;

        if (_editing != null)
        {
            Title = _editing.Name;
            nameEntry.Text = _editing.Name;
            locationEntry.Text = _editing.Location;
            servicePlanEntry.Text = _editing.ServicePlan;
            contactEntry.Text = _editing.Contact;
            phoneEntry.Text = _editing.Phone;
            notesEditor.Text = _editing.Notes;
            dataSheetPicker.SelectedItem = _editing.DataSheet;
            deleteButton.IsVisible = true;
        }
        else
        {
            Title = "New customer";
            deleteButton.IsVisible = false;
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        var name = nameEntry.Text?.Trim();
        if (string.IsNullOrEmpty(name))
        {
            await DisplayAlert("Required", "Customer name is required.", "OK");
            return;
        }

        if (_editing != null)
        {
            _editing.Name = name;
            _editing.Location = locationEntry.Text?.Trim() ?? string.Empty;
            _editing.ServicePlan = servicePlanEntry.Text?.Trim() ?? string.Empty;
            _editing.Contact = contactEntry.Text?.Trim() ?? string.Empty;
            _editing.Phone = phoneEntry.Text?.Trim() ?? string.Empty;
            _editing.Notes = notesEditor.Text?.Trim() ?? string.Empty;
            _editing.DataSheet = dataSheetPicker.SelectedItem?.ToString() ?? DataSheetTypes.Chlorine;

            await _supabase.UpdateCustomerAsync(_editing);
        }
        else
        {
            var customer = new CustomerProfile
            {
                Name = name,
                Location = locationEntry.Text?.Trim() ?? string.Empty,
                ServicePlan = servicePlanEntry.Text?.Trim() ?? string.Empty,
                Contact = contactEntry.Text?.Trim() ?? string.Empty,
                Phone = phoneEntry.Text?.Trim() ?? string.Empty,
                Notes = notesEditor.Text?.Trim() ?? string.Empty,
                DataSheet = dataSheetPicker.SelectedItem?.ToString() ?? DataSheetTypes.Chlorine
            };

            var id = await _supabase.InsertCustomerAsync(customer);
            if (id != null)
            {
                customer.Id = id;
                _customerDirectory.Customers.Add(customer);
            }
        }

        _customerDirectory.SelectedCustomer = null;
        await Shell.Current.GoToAsync("..");
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (_editing == null) return;

        bool confirm = await DisplayAlert("Delete", $"Delete {_editing.Name}?", "Delete", "Cancel");
        if (!confirm) return;

        await _supabase.DeleteCustomerAsync(_editing.Id!);
        _customerDirectory.Customers.Remove(_editing);
        _customerDirectory.SelectedCustomer = null;
        await Shell.Current.GoToAsync("..");
    }
}
