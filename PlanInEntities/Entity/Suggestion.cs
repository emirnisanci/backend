using System;
using System.ComponentModel.DataAnnotations;

namespace PlanIn.Entities.Entity
{
    public class Suggestion : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(20)]
        public string Type { get; set; } = null!; // "Şikayet" veya "Öneri"

        [Required]
        [MaxLength(2000)]
        public string Message { get; set; } = null!;

        [MaxLength(100)]
        public string? Name { get; set; }

        [MaxLength(100)]
        public string? Surname { get; set; }

        [EmailAddress]
        [MaxLength(150)]
        public string? Email { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}