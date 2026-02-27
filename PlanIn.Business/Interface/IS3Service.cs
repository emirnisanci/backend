using Microsoft.AspNetCore.Http;

namespace PlanIn.Business.Interface
{
    public interface IS3Service
    {
        Task<string> UploadFileAsync(IFormFile file,string? folder = "Events");
    }
}
