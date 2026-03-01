using SQLite;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ChemApp
{
    public class RouteDatabase
    {
        private readonly SQLiteAsyncConnection _database;

        public RouteDatabase(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<RouteModel>().Wait();
            _database.CreateTableAsync<RouteStop>().Wait();
            _database.CreateTableAsync<RouteCompletion>().Wait();
        }

        public Task<List<RouteModel>> GetAllRoutesAsync() =>
            _database.Table<RouteModel>().ToListAsync();

        public Task<List<RouteStop>> GetStopsForRouteAsync(int routeId) =>
            _database.Table<RouteStop>()
                     .Where(s => s.RouteId == routeId)
                     .OrderBy(s => s.Position)
                     .ToListAsync();

        public Task<int> SaveRouteAsync(RouteModel route) =>
            _database.InsertAsync(route);

        public Task<int> UpdateRouteAsync(RouteModel route) =>
            _database.UpdateAsync(route);

        public async Task<int> DeleteRouteAsync(RouteModel route)
        {
            var stops = await GetStopsForRouteAsync(route.Id);
            foreach (var stop in stops)
                await _database.DeleteAsync(stop);
            return await _database.DeleteAsync(route);
        }

        public Task<int> SaveStopAsync(RouteStop stop) =>
            _database.InsertAsync(stop);

        public Task<int> UpdateStopAsync(RouteStop stop) =>
            _database.UpdateAsync(stop);

        public Task<int> DeleteStopAsync(RouteStop stop) =>
            _database.DeleteAsync(stop);

        public Task<List<RouteCompletion>> GetCompletionsForRouteAsync(string routeRemoteId) =>
            _database.Table<RouteCompletion>()
                     .Where(c => c.RouteRemoteId == routeRemoteId)
                     .OrderByDescending(c => c.CompletedDate)
                     .ToListAsync();

        public Task<RouteCompletion?> GetCompletionForTodayAsync(string routeRemoteId)
        {
            var today = DateTime.Today;
            return _database.Table<RouteCompletion>()
                            .Where(c => c.RouteRemoteId == routeRemoteId && c.CompletedDate == today)
                            .FirstOrDefaultAsync();
        }

        public Task<int> SaveCompletionAsync(RouteCompletion completion) =>
            _database.InsertAsync(completion);

        public Task<int> UpdateCompletionAsync(RouteCompletion completion) =>
            _database.UpdateAsync(completion);

        public async Task ReplaceStopsForRouteAsync(int routeId, List<RouteStop> stops)
        {
            var existing = await GetStopsForRouteAsync(routeId);
            foreach (var stop in existing)
                await _database.DeleteAsync(stop);

            for (int i = 0; i < stops.Count; i++)
            {
                stops[i].RouteId = routeId;
                stops[i].Position = i;
                stops[i].Id = 0; // reset so Insert assigns new PK
                await _database.InsertAsync(stops[i]);
            }
        }
    }
}
