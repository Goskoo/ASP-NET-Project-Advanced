using ASP_NET_Project.Data.Models;

namespace ASP_NET_Project.ViewModels
{
    public class MineralReviewsViewModel
    {
        public int MineralId { get; set; }
        public double? AverageRating { get; set; }
        public IEnumerable<Review> Reviews { get; set; } = new List<Review>();
        public ReviewFormViewModel Form { get; set; } = new();
    }
}