using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static ASP_NET_Project.Data.Constants.ValidationConstants;

namespace ASP_NET_Project.Data.Models
{
    public class Review
    {
        public int Id { get; set; }

        [Required]
        [ForeignKey(nameof(Mineral))]
        public int MineralId { get; set; }

        public Mineral Mineral { get; set; } = null!;

        [Required]
        [ForeignKey(nameof(User))]
        public string UserId { get; set; } = null!;

        public IdentityUser User { get; set; } = null!;

        [Range(1, 5)]
        public int Rating { get; set; }

        [StringLength(CommentMaxLength)]
        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }
}