using PlanIn.Business.Interface;
using PlanIn.Entities.Entity;

namespace PlanIn.Business.Service
{
    public class ReportService : IReportService
    {
        public byte[] GenerateEventReport(List<Event> events, string format)
        {
            if (format.ToLower() == "excel")
            {
                using var workbook = new ClosedXML.Excel.XLWorkbook();
                var worksheet = workbook.Worksheets.Add("Events");
                worksheet.Cell(1, 1).Value = "ID";
                worksheet.Cell(1, 2).Value = "Title";
                worksheet.Cell(1, 3).Value = "StartDate";
                worksheet.Cell(1, 4).Value = "EndDate";

                for (int i = 0; i < events.Count; i++)
                {
                    worksheet.Cell(i + 2, 1).Value = events[i].Id;
                    worksheet.Cell(i + 2, 2).Value = events[i].Title;
                    worksheet.Cell(i + 2, 3).Value = events[i].StartDate;
                    worksheet.Cell(i + 2, 4).Value = events[i].EndDate;
                }

                using var ms = new MemoryStream();
                workbook.SaveAs(ms);
                return ms.ToArray();
            }

            if (format.ToLower() == "pdf")
            {
                using var ms = new MemoryStream();
                var doc = new iTextSharp.text.Document();
                var writer = iTextSharp.text.pdf.PdfWriter.GetInstance(doc, ms);
                doc.Open();
                doc.Add(new iTextSharp.text.Paragraph("Events Report"));

                foreach (var e in events)
                {
                    doc.Add(new iTextSharp.text.Paragraph($"{e.Id} - {e.Title} ({e.StartDate} - {e.EndDate})"));
                }

                doc.Close();
                return ms.ToArray();
            }

            // fallback CSV
            using var stream = new MemoryStream();
            using var writerCsv = new StreamWriter(stream);
            writerCsv.WriteLine("ID,Title,StartDate,EndDate");
            foreach (var e in events)
            {
                writerCsv.WriteLine($"{e.Id},{e.Title},{e.StartDate},{e.EndDate}");
            }
            writerCsv.Flush();
            return stream.ToArray();
        }
    }
}
