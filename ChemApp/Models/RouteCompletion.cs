using SQLite;

namespace ChemApp
{
    public class RouteCompletion
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string RouteRemoteId { get; set; } = string.Empty;
        public DateTime CompletedDate { get; set; }
        public string? Technician { get; set; }
        public string? Notes { get; set; }
        public string? RemoteId { get; set; }
        public bool IsSynced { get; set; } = false;
    }
}
