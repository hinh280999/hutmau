using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows;
using WorkTimeCalculator.Models;
using WorkTimeCalculator.Services;

namespace WorkTimeCalculator.ViewModels
{
    public class SettingsViewModel : INotifyPropertyChanged
    {
        private readonly StorageService _storage;
        private readonly SettingsModel _model;

        public SettingsViewModel(SettingsModel current, StorageService storage)
        {
            try
            {
                _storage = storage;
                _model = current;

                LunchStartText = TimeOnly.FromTimeSpan(_model.LunchStart).ToString("HH:mm");
                LunchEndText   = TimeOnly.FromTimeSpan(_model.LunchEnd).ToString("HH:mm");
                
                // Kiểm tra và đồng bộ trạng thái Windows Startup
                try
                {
                    var isStartupEnabled = StartupService.IsStartupEnabled();
                    if (_model.StartWithWindows != isStartupEnabled)
                    {
                        _model.StartWithWindows = isStartupEnabled;
                    }
                }
                catch
                {
                    // Bỏ qua lỗi nếu không thể kiểm tra registry
                }

                SaveCommand = new WorkTimeCalculator.Helpers.RelayCommand(Save);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi khởi tạo Settings: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                throw;
            }
        }

        private string _lunchStartText = "12:00";
        private string _lunchEndText   = "13:30";

        public string LunchStartText { get => _lunchStartText; set { _lunchStartText = value; OnPropertyChanged(); } }
        public string LunchEndText   { get => _lunchEndText;   set { _lunchEndText   = value; OnPropertyChanged(); } }

        public bool AutoFillStartTime
        {
            get => _model.AutoFillStartTime;
            set
            {
                _model.AutoFillStartTime = value;
                OnPropertyChanged();
            }
        }

        public bool StartWithWindows
        {
            get => _model.StartWithWindows;
            set
            {
                _model.StartWithWindows = value;
                
                // Tự động cập nhật Windows Startup registry
                if (value)
                {
                    string exePath = Process.GetCurrentProcess().MainModule.FileName;
                    if (!StartupService.EnableStartup(exePath))
                    {
                        MessageBox.Show("Không thể thêm ứng dụng vào Windows Startup. Vui lòng chạy với quyền Administrator.", 
                            "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                        _model.StartWithWindows = false;
                        OnPropertyChanged();
                    }
                }
                else
                {
                    StartupService.DisableStartup();
                }
                
                OnPropertyChanged();
            }
        }

        // Properties for TimePicker binding
        public DateTime? LunchStartTime
        {
            get => DateTime.Today.Add(_model.LunchStart);
            set
            {
                if (value.HasValue)
                {
                    _model.LunchStart = value.Value.TimeOfDay;
                    LunchStartText = TimeOnly.FromTimeSpan(_model.LunchStart).ToString("HH:mm");
                    OnPropertyChanged();
                }
            }
        }

        public DateTime? LunchEndTime
        {
            get => DateTime.Today.Add(_model.LunchEnd);
            set
            {
                if (value.HasValue)
                {
                    _model.LunchEnd = value.Value.TimeOfDay;
                    LunchEndText = TimeOnly.FromTimeSpan(_model.LunchEnd).ToString("HH:mm");
                    OnPropertyChanged();
                }
            }
        }

        public WorkTimeCalculator.Helpers.RelayCommand SaveCommand { get; }

        private void Save()
        {
            try
            {
                // Update from TimePicker values if they exist, otherwise use text
                if (LunchStartTime.HasValue && LunchEndTime.HasValue)
                {
                    _model.LunchStart = LunchStartTime.Value.TimeOfDay;
                    _model.LunchEnd = LunchEndTime.Value.TimeOfDay;
                }
                else
                {
                    _model.LunchStart = TimeOnly.Parse(LunchStartText).ToTimeSpan();
                    _model.LunchEnd = TimeOnly.Parse(LunchEndText).ToTimeSpan();
                }
                
                _model.Validate();

                _storage.SaveSettings(_model);
                MessageBox.Show("Đã lưu cài đặt thành công.", "Cài đặt", MessageBoxButton.OK, MessageBoxImage.Information);
                
                // Close the window - Window will be closed by the command binding
                var window = Application.Current.Windows.OfType<WorkTimeCalculator.Views.SettingsWindow>().FirstOrDefault();
                window?.Close();
            }
            catch (FormatException)
            {
                MessageBox.Show("Định dạng giờ không hợp lệ. Vui lòng nhập giờ hợp lệ (ví dụ: 12:00 PM).", "Xác thực",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể lưu cài đặt:\n{ex.Message}", "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
