namespace PlanIn.Entities.DTOs.Categories
{
    public class CreateCategoryDto
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? IconUrl { get; set; }
        public string? ColorCode { get; set; }
    }
}
