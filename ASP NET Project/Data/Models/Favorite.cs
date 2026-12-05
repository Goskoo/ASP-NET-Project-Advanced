using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ASP_NET_Project.Data.Models
{
    [Index(nameof(MineralId), nameof(UserId), IsUnique = true)]
    public class Favorite
    {
        public int Id { get; set; }

        public int MineralId { get; set; }
        public Mineral Mineral { get; set; } = null!;

        [Required]
        public string UserId { get; set; } = null!;
        public IdentityUser User { get; set; } = null!;

        public DateTime AddedAt { get; set; } = DateTime.UtcNow;
    }
}