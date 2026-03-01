using System.Collections.ObjectModel;

namespace ChemApp;

public partial class CustomersPage : ContentPage
{
    private readonly CustomerDirectory _customerDirectory;

    public ObservableCollection<CustomerProfile> Customers { get; } = new();

    public CustomersPage(CustomerDirectory customerDirectory)
    {
        InitializeComponent();
        _customerDirectory = customerDirectory;
        BindingContext = this;
        ApplyFilter(string.Empty);
    }

    private void ApplyFilter(string searchText)
    {
        Customers.Clear();
        var query = searchText?.Trim().ToLowerInvariant();

        foreach (var customer in _customerDirectory.Customers)
        {
            if (string.IsNullOrWhiteSpace(query) ||
                customer.Name.ToLowerInvariant().Contains(query) ||
                customer.Location.ToLowerInvariant().Contains(query))
            {
                Customers.Add(customer);
            }
        }
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ApplyFilter(customerSearchBar.Text ?? string.Empty);
    }

    private void OnSearchTextChanged(object sender, TextChangedEventArgs e) => ApplyFilter(e.NewTextValue ?? string.Empty);

    private async void OnAddCustomerClicked(object sender, EventArgs e)
    {
        _customerDirectory.SelectedCustomer = null;
        await Shell.Current.GoToAsync(nameof(EditCustomerPage));
    }

    private async void OnCustomerTapped(object sender, TappedEventArgs e)
    {
        if (e.Parameter is CustomerProfile customer)
        {
            _customerDirectory.SelectedCustomer = customer;
            await Shell.Current.GoToAsync(nameof(EditCustomerPage));
        }
    }
}
