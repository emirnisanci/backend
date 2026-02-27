using System.ComponentModel.DataAnnotations;

namespace PlanIn.Entities.Entity;

    public class Country : BaseEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = null!;

    public ICollection<City> Cities { get; set; } = new List<City>();
}