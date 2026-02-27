using System.Collections.ObjectModel;

namespace ChemApp
{
    public class EditableStop
    {
        public string CustomerName { get; set; } = string.Empty;
        public int Position { get; set; }
    }

    [QueryProperty(nameof(RouteId), "RouteId")]
    public partial class EditRoutePage : ContentPage
    {
        private readonly RouteDatabase _routeDatabase;
        private readonly CustomerDirectory _customerDirectory;
        private readonly SupabaseService _supabase;

        private int _routeId;
        private bool _isEditMode;
        private RouteModel? _existingRoute;
        private ObservableCollection<EditableStop> _stops = new();

        public int RouteId
        {
            get => _routeId;
            set
            {
                _routeId = value;
                _isEditMode = value > 0;
            }
        }

        public EditRoutePage(RouteDatabase routeDatabase, CustomerDirectory customerDirectory, SupabaseService supabase)
        {
            InitializeComponent();
            _routeDatabase = routeDatabase;
            _customerDirectory = customerDirectory;
            _supabase = supabase;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            customerPicker.ItemsSource = _customerDirectory.Customers
                .Select(c => c.Name)
                .ToList();

            stopsCollection.ItemsSource = _stops;

            if (_isEditMode)
            {
                pageTitleLabel.Text = "Edit Route";
                Title = "Edit Route";
                deleteRouteButton.IsVisible = true;

                var routes = await _routeDatabase.GetAllRoutesAsync();
                _existingRoute = routes.FirstOrDefault(r => r.Id == _routeId);
                if (_existingRoute != null)
                {
                    routeNameEntry.Text = _existingRoute.Name;
                    var days = (List<string>)dayPicker.ItemsSource;
                    dayPicker.SelectedIndex = days.IndexOf(_existingRoute.DayOfWeek);
                }

                var dbStops = await _routeDatabase.GetStopsForRouteAsync(_routeId);
                _stops.Clear();
                foreach (var s in dbStops)
                    _stops.Add(new EditableStop { CustomerName = s.CustomerName, Position = s.Position });
            }
            else
            {
                pageTitleLabel.Text = "New Route";
                Title = "New Route";
                _stops.Clear();
                _existingRoute = null;
                routeNameEntry.Text = string.Empty;
                dayPicker.SelectedIndex = -1;
            }

            RefreshPositions();
        }

        private void OnAddCustomerClicked(object sender, EventArgs e)
        {
            var name = customerPicker.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(name)) return;
            if (_stops.Any(s => s.CustomerName == name)) return;

            _stops.Add(new EditableStop { CustomerName = name, Position = _stops.Count });
            RefreshPositions();
        }

        private void OnMoveUpClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is EditableStop stop)
            {
                var idx = _stops.IndexOf(stop);
                if (idx <= 0) return;
                _stops.Move(idx, idx - 1);
                RefreshPositions();
            }
        }

        private void OnMoveDownClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is EditableStop stop)
            {
                var idx = _stops.IndexOf(stop);
                if (idx < 0 || idx >= _stops.Count - 1) return;
                _stops.Move(idx, idx + 1);
                RefreshPositions();
            }
        }

        private void OnDeleteStopClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is EditableStop stop)
            {
                _stops.Remove(stop);
                RefreshPositions();
            }
        }

        private void RefreshPositions()
        {
            for (int i = 0; i < _stops.Count; i++)
                _stops[i].Position = i + 1;

            // Force CollectionView refresh
            stopsCollection.ItemsSource = null;
            stopsCollection.ItemsSource = _stops;
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            var name = routeNameEntry.Text?.Trim();
            var day = dayPicker.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(day))
            {
                await DisplayAlert("Validation", "Please enter a route name and select a day.", "OK");
                return;
            }

            int routeId;
            RouteModel savedRoute;
            if (_isEditMode && _existingRoute != null)
            {
                _existingRoute.Name = name;
                _existingRoute.DayOfWeek = day;
                await _routeDatabase.UpdateRouteAsync(_existingRoute);
                await _supabase.UpdateRouteAsync(_existingRoute);
                routeId = _existingRoute.Id;
                savedRoute = _existingRoute;
            }
            else
            {
                var newRoute = new RouteModel { Name = name, DayOfWeek = day };
                await _routeDatabase.SaveRouteAsync(newRoute);
                var remoteId = await _supabase.InsertRouteAsync(newRoute);
                if (remoteId != null)
                {
                    newRoute.RemoteId = remoteId;
                    await _routeDatabase.UpdateRouteAsync(newRoute);
                }
                routeId = newRoute.Id;
                savedRoute = newRoute;
            }

            var stopList = _stops.Select(s => new RouteStop { CustomerName = s.CustomerName }).ToList();
            await _routeDatabase.ReplaceStopsForRouteAsync(routeId, stopList);

            if (!string.IsNullOrEmpty(savedRoute.RemoteId))
            {
                var syncedStops = await _routeDatabase.GetStopsForRouteAsync(routeId);
                await _supabase.PushStopsToSupabaseAsync(savedRoute.RemoteId, syncedStops);
            }

            await Shell.Current.GoToAsync("..");
        }

        private async void OnDeleteRouteClicked(object sender, EventArgs e)
        {
            if (_existingRoute == null) return;

            bool confirm = await DisplayAlert("Delete", $"Delete route '{_existingRoute.Name}'?", "Delete", "Cancel");
            if (!confirm) return;

            if (!string.IsNullOrEmpty(_existingRoute.RemoteId))
                await _supabase.DeleteRouteAsync(_existingRoute.RemoteId);

            await _routeDatabase.DeleteRouteAsync(_existingRoute);
            await Shell.Current.GoToAsync("..");
        }
    }
}
