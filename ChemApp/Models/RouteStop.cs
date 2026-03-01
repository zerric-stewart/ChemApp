using SQLite;

namespace ChemApp
{
    public class RouteStop
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public int RouteId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public int Position { get; set; }
        public string? RemoteId { get; set; }
        public string? RemoteRouteId { get; set; }
    }
}
