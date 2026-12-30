using System.ComponentModel.DataAnnotations;

namespace EvalScreen.Client.Models.Dtos
{
    public class RegisterDto
    {

        [Required]
        [StringLength(100)]
        public string FName { get; set; } = string.Empty;

        public string? LName { get; set; } = string.Empty;

        [Required]
        [EmailAddress(ErrorMessage ="Invalid Email ")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Phone]
        [MinLength(10,ErrorMessage ="Invalid Contact Number")]
        [MaxLength(10)]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        [MinLength(8)]
        [MaxLength(20)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [Compare(nameof(Password))]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
