using PlanIn.Entities.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanIn.Business.Interface
{
    public interface IReportService
    {
        byte[] GenerateEventReport(List<Event> events, string format);
    }
}
