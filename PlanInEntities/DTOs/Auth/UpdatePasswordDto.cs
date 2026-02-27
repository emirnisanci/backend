using System.ComponentModel.DataAnnotations;

namespace PlanIn.Entities.DTOs.Auth
{
    public class UpdatePasswordDto
    {
        [Required]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Eski şifre zorunludur.")]
        public string OldPassword { get; set; } = null!;

        [Required(ErrorMessage = "Yeni şifre zorunludur.")]
        public string NewPassword { get; set; } = null!;
    }
}