namespace PlanIn.Entities.DTOs;

public class JwtUser
{
    public int Id { get; set; }
    public string? Email { get; set; }
    public string? Role { get; set; }
    
    public bool IsAdmin => Role?.Equals("Admin", StringComparison.OrdinalIgnoreCase) == true;
    public bool IsUser => Role?.Equals("User", StringComparison.OrdinalIgnoreCase) == true;
}