using Microsoft.AspNetCore.Identity;

namespace EvalScreen.API.Models.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public string FName { get; set; } = string.Empty;
        public string? LName { get; set; }
    }
}
