using System.Collections.ObjectModel;

namespace ChemApp;

public static class DataSheetTypes
{
    public const string Chlorine = "Chlorine";
    public const string SaltSystem = "Salt system";

    public static IReadOnlyList<string> All { get; } = new[] { Chlorine, SaltSystem };
}

public class CustomerProfile
{
    public string? Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string ServicePlan { get; set; } = string.Empty;
    public string Contact { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public string DataSheet { get; set; } = DataSheetTypes.Chlorine;
}

public class CustomerDirectory
{
    public ObservableCollection<CustomerProfile> Customers { get; } = new();
    public CustomerProfile? SelectedCustomer { get; set; }

    public async Task LoadAsync(SupabaseService supabase)
    {
        var customers = await supabase.GetCustomersAsync();
        Customers.Clear();
        foreach (var c in customers)
            Customers.Add(c);
    }
}
