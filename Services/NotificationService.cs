using System;
using System.Timers;
using System.Windows;

namespace WorkTimeCalculator.Services
{
    /// <summary>
    /// Hiển thị nhắc nhở bằng MessageBox (không dùng NotifyIcon).
    /// </summary>
    public class NotificationService : IDisposable
    {
        private System.Timers.Timer? _timer;

        public void ScheduleReminder(DateTime targetTime, TimeSpan offset, string message)
        {
            _timer?.Stop();
            _timer?.Dispose();
            _timer = null;

            var remindAt = targetTime - offset;
            var due = remindAt - DateTime.Now;
            if (due <= TimeSpan.Zero)
            {
                ShowReminder(message);
                return;
            }

            _timer = new System.Timers.Timer(due.TotalMilliseconds);
            _timer.Elapsed += (_, __) =>
            {
                _timer?.Stop();
                Application.Current.Dispatcher.Invoke(() => ShowReminder(message));
            };
            _timer.AutoReset = false;
            _timer.Start();
        }

        private static void ShowReminder(string message)
        {
            MessageBox.Show(message, "Nhắc nhở", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public void Dispose() => _timer?.Dispose();
    }
}
