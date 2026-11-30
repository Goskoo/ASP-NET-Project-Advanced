using ASP_NET_Project.Data.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ASP_NET_Project.ViewModels
{
    public class MineralListViewModel : MineralQueryModel
    {
        public IEnumerable<Mineral> Minerals { get; set; } = new List<Mineral>();

        public IEnumerable<SelectListItem> Locations { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> Museums { get; set; } = new List<SelectListItem>();

        public int PageSize { get; set; } = 12;
        public int TotalCount { get; set; }

        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    }
}
