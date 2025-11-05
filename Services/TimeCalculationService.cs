using System;
using WorkTimeCalculator.Models;

namespace WorkTimeCalculator.Services
{
    public static class TimeCalculationService
    {
        private static readonly TimeSpan WorkDuration = TimeSpan.FromHours(8);

        public static DateTime ComputeEnd(DateTime start, SettingsModel settings)
        {
            settings.Validate();

            var lunchStart = start.Date + settings.LunchStart;
            var lunchEnd   = start.Date + settings.LunchEnd;
            var lunchDuration = settings.LunchDuration;

            if (start >= lunchStart && start < lunchEnd)
            {
                start = lunchEnd;
            }

            var end = start + WorkDuration;

            if (start >= lunchEnd)
                return end;

            bool crossesLunch = start < lunchStart && end > lunchStart;
            if (crossesLunch)
            {
                end += lunchDuration;
            }

            return end;
        }

        public static TimeSpan ComputeActualWorked(DateTime start, DateTime actualEnd, SettingsModel settings)
        {
            settings.Validate();
            var lunchStart = start.Date + settings.LunchStart;
            var lunchEnd = start.Date + settings.LunchEnd;
            var raw = actualEnd - start;

            var overlapStart = Max(start, lunchStart);
            var overlapEnd   = Min(actualEnd, lunchEnd);
            var overlap = overlapEnd - overlapStart;
            if (overlap > TimeSpan.Zero)
                raw -= overlap;

            if (raw < TimeSpan.Zero) raw = TimeSpan.Zero;
            return raw;

            static DateTime Min(DateTime a, DateTime b) => a <= b ? a : b;
            static DateTime Max(DateTime a, DateTime b) => a >= b ? a : b;
        }
    }
}
