using Microsoft.EntityFrameworkCore;
using PlanIn.Business.Interface;
using PlanIn.DataAccess.EF.Contexts;
using PlanIn.Entities.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanIn.Business.Service
{
    public class OTPService : IOTPService
    {
        private readonly BaseContext _context;

        public OTPService(BaseContext context) => _context = context;

        public async Task<string> GenerateOtp(string emailOrPhone)
        {
            var code = new Random().Next(100000, 999999).ToString();
            var record = new OTPRecord { EmailOrPhone = emailOrPhone, Code = code, ExpireAt = DateTime.UtcNow.AddMinutes(5) };
            await _context.OTPRecords.AddAsync(record);
            await _context.SaveChangesAsync();
            return code;
        }

        public async Task<bool> ValidateOtp(string emailOrPhone, string otp)
        {
            var record = await _context.OTPRecords.OrderByDescending(r => r.Id).FirstOrDefaultAsync(r => r.EmailOrPhone == emailOrPhone);
            return record != null && record.Code == otp && record.ExpireAt > DateTime.UtcNow;
        }
    }
}
