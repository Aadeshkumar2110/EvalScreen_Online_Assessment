using EvalScreen.API.Models.Base;
using System.ComponentModel.DataAnnotations;

namespace EvalScreen.API.Models.Entities
{
    public class Organization:BaseEntity
    {
        [Key]
        public int OrganizationId { get; set; }
        public string OrganizationName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }

    }
}
