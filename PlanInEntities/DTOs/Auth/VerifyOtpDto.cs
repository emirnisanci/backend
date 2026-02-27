namespace PlanIn.Entities.DTOs.Auth;

public class VerifyOtpDto
{
    public string EmailOrPhone { get; set; }
    public string Code { get; set; }
    public string NewPassword { get; set; }
}