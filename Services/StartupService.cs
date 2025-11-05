using System;
using Microsoft.Win32;

namespace WorkTimeCalculator.Services
{
    /// <summary>
    /// Service để quản lý việc thêm ứng dụng vào Windows Startup
    /// </summary>
    public class StartupService
    {
        private const string RegistryKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";
        private const string AppName = "WorkTimeCalculator";

        /// <summary>
        /// Kiểm tra xem ứng dụng có được thêm vào Windows Startup chưa
        /// </summary>
        public static bool IsStartupEnabled()
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(RegistryKey);
                var value = key?.GetValue(AppName);
                return value != null;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Thêm ứng dụng vào Windows Startup
        /// </summary>
        public static bool EnableStartup(string exePath)
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(RegistryKey, true);
                if (key != null)
                {
                    key.SetValue(AppName, $"\"{exePath}\"");
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Xóa ứng dụng khỏi Windows Startup
        /// </summary>
        public static bool DisableStartup()
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(RegistryKey, true);
                if (key != null)
                {
                    key.DeleteValue(AppName, false);
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Lấy đường dẫn file exe của ứng dụng hiện tại
        /// </summary>
        public static string GetExecutablePath()
        {
            // Sử dụng AppContext.BaseDirectory cho single-file apps
            var assemblyLocation = System.Reflection.Assembly.GetExecutingAssembly().Location;
            if (string.IsNullOrEmpty(assemblyLocation))
            {
                // Single-file app: sử dụng Process.GetCurrentProcess().MainModule
                var process = System.Diagnostics.Process.GetCurrentProcess();
                return process.MainModule?.FileName ?? System.AppContext.BaseDirectory;
            }
            return assemblyLocation;
        }
    }
}




