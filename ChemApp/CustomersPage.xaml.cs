using System.Collections.ObjectModel;

namespace ChemApp;

public partial class CustomersPage : ContentPage
{
    private readonly ObservableCollection<CustomerProfile> _allCustomers = new();

    public ObservableCollection<CustomerProfile> Customers { get; } = new();

    public CustomersPage()
    {
        InitializeComponent();
        BindingContext = this;
        SeedCustomers();
        ApplyFilter(string.Empty);
    }

    private void SeedCustomers()
    {
        var seedData = new List<CustomerProfile>
        {
            new("Johnson Pool", "Tempe, AZ", "Weekly service", "Sam Johnson", "(555) 123-4567", "Prefers afternoon visits; heater set to 101°."),
            new("Smith Spa", "Mesa, AZ", "Bi-weekly service", "Dana Smith", "(555) 987-6543", "Cover latch is sticky; watch for foam buildup."),
            new("Community Center", "Gilbert, AZ", "Commercial", "Facility Desk", "(555) 222-3344", "Test early due to public swim lessons at 9am."),
            new("Hilltop Retreat", "Scottsdale, AZ", "Monthly service", "Alex Hill", "(555) 444-1111", "Salt cell cleaned last month; inspect in two weeks."),
        };

        foreach (var customer in seedData)
            _allCustomers.Add(customer);
    }

    private void ApplyFilter(string searchText)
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

    private void OnSearchTextChanged(object sender, TextChangedEventArgs e) => ApplyFilter(e.NewTextValue ?? string.Empty);
}

public record CustomerProfile(string Name, string Location, string ServicePlan, string Contact, string Phone, string Notes);
