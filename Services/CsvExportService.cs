using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using WorkTimeCalculator.Models;

namespace WorkTimeCalculator.Services
{
    public static class CsvExportService
    {
        public static void Export(string path, IEnumerable<WorkDayEntry> items)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Ngày,Bắt đầu,Kết thúc gợi ý,Kết thúc thực tế,Kế hoạch (giờ),Thực tế (giờ)");

            foreach (var i in items)
            {
                string fmt(DateTime dt) => dt.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
                string? fmtOpt(DateTime? dt) => dt.HasValue ? fmt(dt.Value) : "";

                sb.AppendLine(string.Join(",",
                    i.Date.ToString("yyyy-MM-dd"),
                    fmt(i.StartTime),
                    fmt(i.CalculatedEndTime),
                    fmtOpt(i.ActualEndTime),
                    i.TotalPlannedWork.TotalHours.ToString(CultureInfo.InvariantCulture),
                    i.ActualWorked?.TotalHours.ToString(CultureInfo.InvariantCulture) ?? ""
                ));
            }

            File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
        }
    }
}
