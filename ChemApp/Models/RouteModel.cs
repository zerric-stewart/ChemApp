using SQLite;

namespace ChemApp
{
    public class RouteModel
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string DayOfWeek { get; set; } = string.Empty;
        public string? RemoteId { get; set; }
    }
}
