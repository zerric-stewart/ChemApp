using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ChemApp;

public static class DataSheetTypes
{
    public const string Chlorine = "Chlorine";
    public const string SaltSystem = "Salt system";

    public static IReadOnlyList<string> All { get; } = new[] { Chlorine, SaltSystem };
}

public class CustomerProfile : INotifyPropertyChanged
{
    public string Name { get; }
    public string Location { get; }
    public string ServicePlan { get; }
    public string Contact { get; }
    public string Phone { get; }
    public string Notes { get; }

    string _dataSheet = DataSheetTypes.Chlorine;
    public string DataSheet
    {
        get => _dataSheet;
        set => SetProperty(ref _dataSheet, value);
    }

    public CustomerProfile(string name, string location, string servicePlan, string contact, string phone, string notes, string dataSheet)
    {
        Name = name;
        Location = location;
        ServicePlan = servicePlan;
        Contact = contact;
        Phone = phone;
        Notes = notes;
        DataSheet = dataSheet;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected bool SetProperty<T>(ref T storage, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(storage, value))
            return false;

        storage = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        return true;
    }
}

public class CustomerDirectory
{
    public ObservableCollection<CustomerProfile> Customers { get; } = new();

    public CustomerDirectory()
    {
        if (Customers.Count == 0)
        {
            Seed();
        }
    }

    void Seed()
    {
        Customers.Add(new CustomerProfile("Johnson Pool", "Tempe, AZ", "Weekly service", "Sam Johnson", "(555) 123-4567", "Prefers afternoon visits; heater set to 101°.", DataSheetTypes.Chlorine));
        Customers.Add(new CustomerProfile("Smith Spa", "Mesa, AZ", "Bi-weekly service", "Dana Smith", "(555) 987-6543", "Cover latch is sticky; watch for foam buildup.", DataSheetTypes.Chlorine));
        Customers.Add(new CustomerProfile("Community Center", "Gilbert, AZ", "Commercial", "Facility Desk", "(555) 222-3344", "Test early due to public swim lessons at 9am.", DataSheetTypes.Chlorine));
        Customers.Add(new CustomerProfile("Hilltop Retreat", "Scottsdale, AZ", "Monthly service", "Alex Hill", "(555) 444-1111", "Salt cell cleaned last month; inspect in two weeks.", DataSheetTypes.SaltSystem));
    }
}
