using System;

namespace WorkTimeCalculator.Models
{
    public class SettingsModel
    {
        public TimeSpan LunchStart { get; set; } = new(12, 0, 0);
        public TimeSpan LunchEnd   { get; set; } = new(13, 30, 0);

        public TimeSpan LunchDuration => LunchEnd - LunchStart;
        public double WorkHoursPerDay { get; set; } = 8.0;
        public TimeSpan BreakDuration => LunchDuration;
        
        /// <summary>
        /// Tự động điền thời gian hiện tại khi khởi động ứng dụng
        /// </summary>
        public bool AutoFillStartTime { get; set; } = true;
        
        /// <summary>
        /// Tự động khởi động ứng dụng cùng Windows
        /// </summary>
        public bool StartWithWindows { get; set; } = false;

        public void Validate()
        {
            if (LunchEnd <= LunchStart)
                throw new InvalidOperationException("Giờ kết thúc nghỉ trưa phải sau giờ bắt đầu.");
            if (LunchDuration.TotalMinutes <= 0)
                throw new InvalidOperationException("Thời lượng nghỉ trưa phải dương.");
        }
    }
}
