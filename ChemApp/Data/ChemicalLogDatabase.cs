using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChemApp
{
    public class ChemicalLogDatabase
    {
        private readonly SQLiteAsyncConnection _database;

        public ChemicalLogDatabase(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<ChemicalLog>().Wait();
        }

        public Task<List<ChemicalLog>> GetLogsAsync() =>
            _database.Table<ChemicalLog>().OrderByDescending(l => l.Date).ToListAsync();

        public Task<List<ChemicalLog>> GetLogsForCustomerAsync(string customerName) =>
            _database.Table<ChemicalLog>().Where(l => l.Name == customerName).OrderByDescending(l => l.Date).ToListAsync();

        public Task<List<ChemicalLog>> GetUnsyncedLogsAsync() =>
            _database.Table<ChemicalLog>().Where(l => !l.IsSynced).ToListAsync();

        public Task<ChemicalLog?> GetLogByRemoteIdAsync(string remoteId) =>
            _database.Table<ChemicalLog>().Where(l => l.RemoteId == remoteId).FirstOrDefaultAsync();

        public Task<int> SaveLogAsync(ChemicalLog log) =>
            _database.InsertAsync(log);

        public Task<int> UpdateLogAsync(ChemicalLog log) =>
            _database.UpdateAsync(log);

        public Task<int> DeleteLogAsync(ChemicalLog log) =>
            _database.DeleteAsync(log);
    }

}
