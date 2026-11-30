using ASP_NET_Project.Data.Enum;

namespace ASP_NET_Project.ViewModels
{
    public class MineralQueryModel
    {
        public string? SearchTerm { get; set; }
        public MineralCategory? Category { get; set; }
        public int? LocationId { get; set; }
        public int? MuseumId { get; set; }
        public int Page { get; set; } = 1;
    }
}
