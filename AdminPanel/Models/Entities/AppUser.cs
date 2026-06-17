using Microsoft.AspNetCore.Identity;

namespace AdminPanel.Models.Entities
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime? LastLoginDate { get; set; }
    }
}
