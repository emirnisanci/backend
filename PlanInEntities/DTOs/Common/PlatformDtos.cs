using System.ComponentModel.DataAnnotations;

namespace PlanIn.Entities.DTOs.Common
{
    public class PlatformDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? IconUrl { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreatePlatformRequest
    {
        [Required(ErrorMessage = "Platform adı zorunludur")]
        [StringLength(100, ErrorMessage = "Platform adı en fazla 100 karakter olabilir")]
        public string Name { get; set; }
        
        [StringLength(500)]
        public string? Description { get; set; }
        
        [StringLength(500)]
        public string? IconUrl { get; set; }
    }

    public class UpdatePlatformRequest
    {
        [Required(ErrorMessage = "Platform adı zorunludur")]
        [StringLength(100, ErrorMessage = "Platform adı en fazla 100 karakter olabilir")]
        public string Name { get; set; }
        
        [StringLength(500)]
        public string? Description { get; set; }
        
        [StringLength(500)]
        public string? IconUrl { get; set; }
        
        public bool IsActive { get; set; }
    }
}
