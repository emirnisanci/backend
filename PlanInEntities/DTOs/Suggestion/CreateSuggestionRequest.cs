using System.ComponentModel.DataAnnotations;

namespace PlanIn.Entities.DTOs.Suggestions
{
    public class CreateSuggestionRequest
    {
        [Required]
        public string Type { get; set; } = null!; // Şikayet veya Öneri

        [Required]
        public string Message { get; set; } = null!;

        [Required]
        public string Name { get; set; } = null!;

        [Required]
        public string Surname { get; set; } = null!;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;
    }
}