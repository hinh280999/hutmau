using System;

namespace WorkTimeCalculator.Models
{
    public class WorkDayEntry
    {
        public DateTime Date { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime CalculatedEndTime { get; set; }
        public DateTime? ActualEndTime { get; set; }
        public TimeSpan TotalPlannedWork { get; set; } = TimeSpan.FromHours(8);
        public TimeSpan? ActualWorked { get; set; }

        /// <summary>
        /// Tổng số giờ làm việc (sử dụng ActualWorked nếu có, nếu không thì dùng TotalPlannedWork)
        /// </summary>
        public double TotalHours => (ActualWorked ?? TotalPlannedWork).TotalHours;

        public override string ToString() =>
            $"{Date:yyyy-MM-dd} | Bắt đầu: {StartTime:t} | Kết thúc (gợi ý): {CalculatedEndTime:t} | Kết thúc (thực tế): {ActualEndTime:t}";
    }
}
