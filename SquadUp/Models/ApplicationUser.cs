using Microsoft.AspNetCore.Identity;

namespace SquadUp.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? DiscordId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
