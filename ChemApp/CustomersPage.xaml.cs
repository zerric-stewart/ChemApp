using System.Collections.ObjectModel;

namespace ChemApp;

public partial class CustomersPage : ContentPage
{
    readonly CustomerDirectory _customerDirectory;
    readonly ObservableCollection<CustomerProfile> _allCustomers;

    public ObservableCollection<CustomerProfile> Customers { get; } = new();

    public CustomersPage(CustomerDirectory customerDirectory)
    {
        InitializeComponent();
        BindingContext = this;

        _customerDirectory = customerDirectory;
        _allCustomers = _customerDirectory.Customers;
        ApplyFilter(string.Empty);
    }

    void ApplyFilter(string searchText)
    {
        Customers.Clear();
        var query = searchText?.Trim().ToLowerInvariant();

        foreach (var customer in _allCustomers)
        {
            if (string.IsNullOrWhiteSpace(query) ||
                customer.Name.ToLowerInvariant().Contains(query) ||
                customer.Location.ToLowerInvariant().Contains(query))
            {
                Customers.Add(customer);
            }
        }
    }

    void OnSearchTextChanged(object sender, TextChangedEventArgs e) => ApplyFilter(e.NewTextValue ?? string.Empty);
}
