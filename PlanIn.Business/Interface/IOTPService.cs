using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanIn.Business.Interface
{
    public interface IOTPService
    {
        Task<string> GenerateOtp(string emailOrPhone);
        Task<bool> ValidateOtp(string emailOrPhone, string otp);
    }
}
