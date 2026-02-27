using System.ComponentModel.DataAnnotations;

namespace PlanIn.Entities.Entity;

    public class City : BaseEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = null!;

    public int CountryId { get; set; }
    public Country Country { get; set; } = null!;

}