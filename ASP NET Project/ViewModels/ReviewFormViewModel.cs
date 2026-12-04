using System.ComponentModel.DataAnnotations;
using static ASP_NET_Project.Data.Constants.ValidationConstants;

namespace ASP_NET_Project.ViewModels
{
    public class ReviewFormViewModel
    {
        public int MineralId { get; set; }

        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
        public int Rating { get; set; }

        [StringLength(CommentMaxLength, ErrorMessage = "Comment must be at most {1} characters.")]
        public string? Comment { get; set; }
    }
}
