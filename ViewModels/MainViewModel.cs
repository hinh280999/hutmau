using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Data;
using Microsoft.Win32;
using WorkTimeCalculator.Helpers;
using WorkTimeCalculator.Models;
using WorkTimeCalculator.Services;

namespace WorkTimeCalculator.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly StorageService _storage = new();
        private readonly NotificationService _notify = new();
        private SettingsModel _settings;

        public MainViewModel()
        {
            _settings = _storage.LoadSettings();
            Date = DateTime.Today;
            
            // Khởi tạo History TRƯỚC khi tính toán để tránh lỗi null reference
            History = new ObservableCollection<WorkDayEntry>(_storage.LoadHistory().OrderByDescending(x => x.Date));
            HistoryView = CollectionViewSource.GetDefaultView(History);
            HistoryView.Filter = FilterHistory;
            
            // Bật auto-calculate trước khi set StartTime để đảm bảo tự động tính toán
            AutoCalculate = true;
            
            // Tự động điền thời gian hiện tại nếu setting được bật
            if (_settings.AutoFillStartTime)
            {
                StartTimeSpan = DateTime.Now.TimeOfDay;
                UpdateTimeSelectors();
                // Tính toán ngay sau khi điền thời gian tự động
                CalculateEndTime();
            }
            else
            {
                StartTimeSpan = new TimeSpan(8, 0, 0);
                UpdateTimeSelectors();
                // Vẫn tính toán với giá trị mặc định
                CalculateEndTime();
            }

            CalculateCommand = new RelayCommand(CalculateEndTime);
            LogActualCommand = new RelayCommand(LogActualEndTime, () => ActualEndTimeSpan.HasValue);
            RemoveSelectedCommand = new RelayCommand(RemoveSelected, () => SelectedHistoryItem != null);
            ExportCsvCommand = new RelayCommand(ExportCsv);
            OpenSettingsCommand = new RelayCommand(OpenSettings);
            ToggleThemeCommand = new RelayCommand(ToggleTheme);
            ClearFilterCommand = new RelayCommand(() => { FilterText = string.Empty; HistoryView.Refresh(); });
            SetCurrentTimeCommand = new RelayCommand(SetCurrentTime);
            LogEntryForTodayCommand = new RelayCommand(LogEntryForToday, () => CanCalculate);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        private DateTime _date;
        public DateTime Date 
        { 
            get => _date; 
            set 
            { 
                if (_date != value)
                {
                    _date = value; 
                    OnPropertyChanged(); 
                    OnPropertyChanged(nameof(SelectedDate));
                    
                    // Tự động tính lại khi Date thay đổi nếu đã có StartTime
                    if (AutoCalculate && StartTimeSpan != default && value != default)
                    {
                        CalculateEndTime();
                    }
                }
            } 
        }
        
        // Alias for XAML binding
        public DateTime? SelectedDate
        {
            get => Date;
            set { if (value.HasValue) Date = value.Value; }
        }

        private TimeSpan _startTimeSpan;
        public TimeSpan StartTimeSpan
        {
            get => _startTimeSpan;
            set
            {
                if (_startTimeSpan != value)
                {
                    _startTimeSpan = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(StartTime));
                    OnPropertyChanged(nameof(CanCalculate));
                    
                    // Tự động tính toán khi StartTime thay đổi
                    if (AutoCalculate && Date != default && value != default)
                    {
                        CalculateEndTime();
                    }
                }
            }
        }

        // For MaterialDesign TimePicker binding (backward compatibility)
        public DateTime? StartTime
        {
            get => DateTime.Today.Add(StartTimeSpan);
            set
            {
                if (value.HasValue)
                {
                    var newTime = value.Value.TimeOfDay;
                    if (newTime != StartTimeSpan)
                    {
                        StartTimeSpan = newTime;
                        UpdateTimeSelectors();
                        // Tính toán tự động khi StartTime thay đổi (đã được xử lý trong StartTimeSpan setter)
                    }
                }
            }
        }

        // Properties cho ComboBox chọn giờ/phút
        private object? _selectedHour;
        public object? SelectedHour
        {
            get => _selectedHour;
            set
            {
                _selectedHour = value;
                OnPropertyChanged();
                UpdateTimeFromSelectors();
            }
        }

        private object? _selectedMinute;
        public object? SelectedMinute
        {
            get => _selectedMinute;
            set
            {
                _selectedMinute = value;
                OnPropertyChanged();
                UpdateTimeFromSelectors();
            }
        }

        private object? _selectedAmPm;
        public object? SelectedAmPm
        {
            get => _selectedAmPm;
            set
            {
                _selectedAmPm = value;
                OnPropertyChanged();
                UpdateTimeFromSelectors();
            }
        }

        private string _startTimeText = "";
        public string StartTimeText
        {
            get => _startTimeText;
            set
            {
                _startTimeText = value;
                OnPropertyChanged();
                ParseAndUpdateTimeFromText(value);
            }
        }

        private void UpdateTimeFromSelectors()
        {
            try
            {
                if (_selectedHour is System.Windows.Controls.ComboBoxItem hourItem &&
                    _selectedMinute is System.Windows.Controls.ComboBoxItem minuteItem &&
                    _selectedAmPm is System.Windows.Controls.ComboBoxItem amPmItem)
                {
                    var hour = int.Parse(hourItem.Tag?.ToString() ?? "8");
                    var minute = int.Parse(minuteItem.Tag?.ToString() ?? "0");
                    var amPm = amPmItem.Tag?.ToString() ?? "AM";

                    if (amPm == "PM" && hour != 12) hour += 12;
                    if (amPm == "AM" && hour == 12) hour = 0;

                    // Chỉ update nếu khác giá trị hiện tại để tránh loop
                    var newTimeSpan = new TimeSpan(hour, minute, 0);
                    if (newTimeSpan != StartTimeSpan)
                    {
                        StartTimeSpan = newTimeSpan;
                        var displayHour = (hour % 12 == 0) ? 12 : (hour % 12);
                        StartTimeText = $"{displayHour}:{minute:D2} {amPm}";
                    }
                }
            }
            catch { }
        }

        private void UpdateTimeSelectors()
        {
            try
            {
                var hour = StartTimeSpan.Hours;
                var minute = StartTimeSpan.Minutes;
                var isPM = hour >= 12;
                var displayHour = hour == 0 ? 12 : (hour > 12 ? hour - 12 : hour);

                // Cập nhật text
                StartTimeText = $"{displayHour}:{minute:D2} {(isPM ? "PM" : "AM")}";
                
                // Tạo ComboBoxItem tạm để set SelectedItem (sẽ được xử lý trong code-behind)
                // Hoặc trigger event để code-behind xử lý
                OnPropertyChanged(nameof(StartTimeSpan));
            }
            catch { }
        }

        private void ParseAndUpdateTimeFromText(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return;

            try
            {
                // Thử parse nhiều định dạng
                DateTime? parsedTime = null;

                // Định dạng: "8:04 AM" hoặc "8:04 PM"
                if (System.DateTime.TryParseExact(text.Trim(), new[] { "h:mm tt", "h:m tt", "hh:mm tt", "H:mm" }, 
                    System.Globalization.CultureInfo.InvariantCulture, 
                    System.Globalization.DateTimeStyles.None, out var dt))
                {
                    parsedTime = dt;
                }
                // Định dạng: "08:04"
                else if (System.DateTime.TryParseExact(text.Trim(), new[] { "HH:mm", "H:mm" }, 
                    System.Globalization.CultureInfo.InvariantCulture, 
                    System.Globalization.DateTimeStyles.None, out var dt2))
                {
                    parsedTime = dt2;
                }
                // Thử parse tự động
                else if (System.DateTime.TryParse(text.Trim(), out var dt3))
                {
                    parsedTime = dt3;
                }

                if (parsedTime.HasValue)
                {
                    StartTimeSpan = parsedTime.Value.TimeOfDay;
                }
            }
            catch { }
        }

        private TimeSpan? _actualEndTimeSpan;
        public TimeSpan? ActualEndTimeSpan
        {
            get => _actualEndTimeSpan;
            set { _actualEndTimeSpan = value; OnPropertyChanged(); OnPropertyChanged(nameof(ActualEndTime)); }
        }

        // For MaterialDesign TimePicker binding
        public DateTime? ActualEndTime
        {
            get => ActualEndTimeSpan.HasValue ? DateTime.Today.Add(ActualEndTimeSpan.Value) : null;
            set
            {
                if (value.HasValue)
                {
                    ActualEndTimeSpan = value.Value.TimeOfDay;
                }
                else
                {
                    ActualEndTimeSpan = null;
                }
            }
        }

        private DateTime? _calculatedEnd;
        public DateTime? CalculatedEnd
        {
            get => _calculatedEnd;
            set { _calculatedEnd = value; OnPropertyChanged(); OnPropertyChanged(nameof(CalculatedEndDisplay)); }
        }

        public string CalculatedEndDisplay =>
            CalculatedEnd.HasValue ? $"Giờ kết thúc gợi ý: {CalculatedEnd.Value:t}" : "—";

        // For XAML binding
        public string CalculatedEndTime =>
            CalculatedEnd.HasValue ? CalculatedEnd.Value.ToString("hh:mm tt") : "—";

        public string ResultBreakdown
        {
            get
            {
                if (!CalculatedEnd.HasValue || StartTimeSpan == default) return "";
                var start = Date.Date + StartTimeSpan;
                var end = CalculatedEnd.Value;
                var totalSpan = end - start;
                var workHours = _settings.WorkHoursPerDay;
                var breakDuration = _settings.BreakDuration.TotalMinutes;
                
                // Tính toán thời gian làm việc thực tế (loại bỏ giờ nghỉ)
                var lunchStart = Date.Date + _settings.LunchStart;
                var lunchEnd = Date.Date + _settings.LunchEnd;
                var workTime = workHours;
                
                // Kiểm tra nếu có cắt qua giờ nghỉ
                if (start < lunchEnd && end > lunchStart)
                {
                    workTime = workHours;
                }
                
                return $"{workHours:F1} giờ làm việc + {breakDuration:F0} phút nghỉ = {totalSpan.TotalHours:F2} giờ tổng";
            }
        }

        public bool CanCalculate => StartTimeSpan != default && Date != default;

        private bool _autoCalculate;
        public bool AutoCalculate { get => _autoCalculate; set { _autoCalculate = value; OnPropertyChanged(); } }

        public ObservableCollection<WorkDayEntry> History { get; }
        public ICollectionView HistoryView { get; }

        // Alias for XAML binding
        public ObservableCollection<WorkDayEntry> HistoryEntries => History;

        private string _filterText = "";
        public string FilterText
        {
            get => _filterText;
            set { _filterText = value; OnPropertyChanged(); HistoryView.Refresh(); }
        }

        private WorkDayEntry? _selectedHistoryItem;
        public WorkDayEntry? SelectedHistoryItem
        {
            get => _selectedHistoryItem;
            set { _selectedHistoryItem = value; OnPropertyChanged(); }
        }

        public double WeeklyTotalHours => History.Where(x => IsInSameWeek(x.Date, Date))
            .Sum(x => (x.ActualWorked ?? x.TotalPlannedWork).TotalHours);

        public double MonthlyTotalHours => History.Where(x => x.Date.Year == Date.Year && x.Date.Month == Date.Month)
            .Sum(x => (x.ActualWorked ?? x.TotalPlannedWork).TotalHours);

        // Properties cho summary cards
        public string TodayHours
        {
            get
            {
                var today = History.FirstOrDefault(h => h.Date.Date == DateTime.Today);
                if (today == null) return "0h 0m";
                var hours = (today.ActualWorked ?? today.TotalPlannedWork).TotalHours;
                return $"{Math.Floor(hours)}h {Math.Round((hours % 1) * 60)}m";
            }
        }

        public string ThisWeekHours
        {
            get
            {
                var hours = WeeklyTotalHours;
                var standardWeek = 40.0; // 40 giờ/tuần
                var overtime = hours - standardWeek;
                var result = $"{Math.Floor(hours)}h {Math.Round((hours % 1) * 60)}m";
                if (overtime > 0)
                {
                    return result + $"\n+{overtime:F2}h Overtime";
                }
                return result;
            }
        }

        public string AverageStartTime
        {
            get
            {
                var weekEntries = History.Where(x => IsInSameWeek(x.Date, Date)).ToList();
                if (!weekEntries.Any()) return "—";
                var avgTicks = weekEntries.Average(e => e.StartTime.TimeOfDay.Ticks);
                var avgTime = TimeSpan.FromTicks((long)avgTicks);
                return new DateTime(DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Day)
                    .Add(avgTime).ToString("h:mm tt");
            }
        }

        public RelayCommand CalculateCommand { get; }
        public RelayCommand LogActualCommand { get; }
        public RelayCommand RemoveSelectedCommand { get; }
        public RelayCommand ExportCsvCommand { get; }
        public RelayCommand OpenSettingsCommand { get; }
        public RelayCommand ToggleThemeCommand { get; }
        public RelayCommand ClearFilterCommand { get; }

        // Aliases for XAML bindings
        public RelayCommand LogEntryCommand => LogEntryForTodayCommand;
        public RelayCommand ExportCommand => ExportCsvCommand;
        public RelayCommand SetCurrentTimeCommand { get; }
        public RelayCommand LogEntryForTodayCommand { get; }

        public bool IsDarkTheme { get; private set; } = FalseDefaultDark();

        private static bool FalseDefaultDark() => false;

        private void CalculateEndTime()
        {
            try
            {
                var start = Date.Date + StartTimeSpan;
                var end = TimeCalculationService.ComputeEnd(start, _settings);
                CalculatedEnd = end;
                OnPropertyChanged(nameof(CalculatedEndTime));
                OnPropertyChanged(nameof(ResultBreakdown));
                OnPropertyChanged(nameof(CanCalculate));

                // History đã được khởi tạo trong constructor
                var existing = History.FirstOrDefault(h => h.Date.Date == Date.Date);
                if (existing != null) History.Remove(existing);

                var entry = new WorkDayEntry { Date = Date, StartTime = start, CalculatedEndTime = end };
                History.Insert(0, entry);
                
                // Lưu history
                _storage.SaveHistory(History.ToList());

                _notify.ScheduleReminder(end, TimeSpan.FromMinutes(15), $"Sắp hết giờ. Kết thúc gợi ý: {end:t}");

                OnPropertyChanged(nameof(WeeklyTotalHours));
                OnPropertyChanged(nameof(MonthlyTotalHours));
                OnPropertyChanged(nameof(TodayHours));
                OnPropertyChanged(nameof(ThisWeekHours));
                OnPropertyChanged(nameof(AverageStartTime));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tính giờ kết thúc.\n{ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SetCurrentTime()
        {
            // Set ActualEndTime = thời gian hiện tại
            ActualEndTime = DateTime.Now;
        }

        private void LogEntryForToday()
        {
            try
            {
                // Đảm bảo đã tính toán calculated end time trước
                if (!CalculatedEnd.HasValue)
                {
                    CalculateEndTime();
                }

                var start = Date.Date + StartTimeSpan;
                var calculatedEnd = CalculatedEnd ?? TimeCalculationService.ComputeEnd(start, _settings);
                
                // Tìm entry hiện có cho ngày hôm nay
                var existing = History.FirstOrDefault(h => h.Date.Date == Date.Date);
                if (existing != null)
                {
                    // Cập nhật entry hiện có
                    existing.StartTime = start;
                    existing.CalculatedEndTime = calculatedEnd;
                    
                    // Nếu có ActualEndTime thì lưu vào entry
                    if (ActualEndTimeSpan.HasValue)
                    {
                        var actualEnd = Date.Date + ActualEndTimeSpan.Value;
                        if (actualEnd >= start)
                        {
                            existing.ActualEndTime = actualEnd;
                            existing.ActualWorked = TimeCalculationService
                                .ComputeActualWorked(start, actualEnd, _settings);
                        }
                    }
                    else
                    {
                        // Nếu không có actual end time, chỉ lưu calculated
                        existing.ActualEndTime = null;
                        existing.ActualWorked = null;
                    }
                }
                else
                {
                    // Tạo entry mới
                    var entry = new WorkDayEntry 
                    { 
                        Date = Date, 
                        StartTime = start, 
                        CalculatedEndTime = calculatedEnd 
                    };
                    
                    // Nếu có ActualEndTime thì lưu vào entry
                    if (ActualEndTimeSpan.HasValue)
                    {
                        var actualEnd = Date.Date + ActualEndTimeSpan.Value;
                        if (actualEnd >= start)
                        {
                            entry.ActualEndTime = actualEnd;
                            entry.ActualWorked = TimeCalculationService
                                .ComputeActualWorked(start, actualEnd, _settings);
                        }
                    }
                    
                    History.Insert(0, entry);
                }

                // Lưu history
                _storage.SaveHistory(History.ToList());

                // Cập nhật summary
                OnPropertyChanged(nameof(WeeklyTotalHours));
                OnPropertyChanged(nameof(MonthlyTotalHours));
                OnPropertyChanged(nameof(TodayHours));
                OnPropertyChanged(nameof(ThisWeekHours));
                OnPropertyChanged(nameof(AverageStartTime));

                // Hiển thị thông báo
                if (ActualEndTimeSpan.HasValue)
                {
                    MessageBox.Show($"Đã lưu entry cho hôm nay với giờ kết thúc thực tế: {Date.Date.Add(ActualEndTimeSpan.Value):t}", 
                        "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show($"Đã lưu entry cho hôm nay với giờ kết thúc gợi ý: {calculatedEnd:t}", 
                        "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lưu entry:\n{ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LogActualEndTime()
        {
            // Use current date entry if no history item selected
            var entry = SelectedHistoryItem;
            if (entry == null)
            {
                // Try to find today's entry
                entry = History.FirstOrDefault(h => h.Date.Date == Date.Date);
                if (entry == null && CalculatedEnd.HasValue)
                {
                    // Create new entry for today
                    entry = new WorkDayEntry { Date = Date, StartTime = Date.Date + StartTimeSpan, CalculatedEndTime = CalculatedEnd.Value };
                    History.Insert(0, entry);
                }
            }

            if (entry == null || !ActualEndTimeSpan.HasValue)
            {
                MessageBox.Show("Vui lòng nhập giờ kết thúc thực tế.", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                var actualEnd = entry.Date.Date + ActualEndTimeSpan.Value;
                if (actualEnd < entry.StartTime)
                {
                    MessageBox.Show("Giờ kết thúc thực tế không được trước giờ bắt đầu.", "Xác thực",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                entry.ActualEndTime = actualEnd;
                entry.ActualWorked = TimeCalculationService
                    .ComputeActualWorked(entry.StartTime, actualEnd, _settings);

                _storage.SaveHistory(History.ToList());
                OnPropertyChanged(nameof(WeeklyTotalHours));
                OnPropertyChanged(nameof(MonthlyTotalHours));
                OnPropertyChanged(nameof(TodayHours));
                OnPropertyChanged(nameof(ThisWeekHours));
                OnPropertyChanged(nameof(AverageStartTime));
                
                // Clear actual end time after logging
                ActualEndTimeSpan = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi ghi giờ thực tế.\n{ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RemoveSelected()
        {
            if (SelectedHistoryItem == null) return;
            History.Remove(SelectedHistoryItem);
            _storage.SaveHistory(History.ToList());
            OnPropertyChanged(nameof(WeeklyTotalHours));
            OnPropertyChanged(nameof(MonthlyTotalHours));
        }

        private void ExportCsv()
        {
            try
            {
                var dlg = new SaveFileDialog { Filter = "CSV (*.csv)|*.csv", FileName = $"LichSuGioLam_{DateTime.Now:yyyyMMdd_HHmm}.csv" };
                if (dlg.ShowDialog() == true)
                {
                    CsvExportService.Export(dlg.FileName, History);
                    MessageBox.Show("Đã xuất CSV thành công.", "Xuất CSV", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Xuất CSV thất bại.\n{ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OpenSettings()
        {
            try
            {
                var vm = new SettingsViewModel(_settings, _storage);
                var win = new WorkTimeCalculator.Views.SettingsWindow 
                { 
                    DataContext = vm, 
                    Owner = Application.Current.MainWindow 
                };
                
                win.ShowDialog();

                // Reload settings after dialog closes
                _settings = _storage.LoadSettings();

                // Recalculate if needed
                if (CalculatedEnd.HasValue)
                {
                    try
                    {
                        var start = Date.Date + StartTimeSpan;
                        CalculatedEnd = TimeCalculationService.ComputeEnd(start, _settings);
                        OnPropertyChanged(nameof(CalculatedEndTime));
                        OnPropertyChanged(nameof(ResultBreakdown));
                        OnPropertyChanged(nameof(CalculatedEndDisplay));
                    }
                    catch { }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể mở cửa sổ cài đặt:\n{ex.Message}", "Lỗi", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ToggleTheme()
        {
            // Simple theme switch by swapping brush values at runtime.
            var app = Application.Current;
            if (app == null) return;

            IsDarkTheme = !IsDarkTheme;
            if (IsDarkTheme)
            {
                app.Resources["BgBrush"] = app.Resources["BgBrush_Dark"];
                app.Resources["CardBrush"] = app.Resources["CardBrush_Dark"];
                app.Resources["TextBrush"] = app.Resources["TextBrush_Dark"];
                app.Resources["SubTextBrush"] = app.Resources["SubTextBrush_Dark"];
                app.Resources["BorderBrush"] = app.Resources["BorderBrush_Dark"];
            }
            else
            {
                app.Resources["BgBrush"] = app.Resources["BgBrush_Light"];
                app.Resources["CardBrush"] = app.Resources["CardBrush_Light"];
                app.Resources["TextBrush"] = app.Resources["TextBrush_Light"];
                app.Resources["SubTextBrush"] = app.Resources["SubTextBrush_Light"];
                app.Resources["BorderBrush"] = app.Resources["BorderBrush_Light"];
            }

            OnPropertyChanged(nameof(IsDarkTheme));
        }

        private bool FilterHistory(object o)
        {
            if (string.IsNullOrWhiteSpace(FilterText)) return true;
            if (o is not WorkDayEntry e) return false;
            var s = FilterText.Trim().ToLowerInvariant();
            return e.Date.ToString("yyyy-MM-dd").Contains(s)
                || e.StartTime.ToString("t").ToLowerInvariant().Contains(s)
                || e.CalculatedEndTime.ToString("t").ToLowerInvariant().Contains(s)
                || (e.ActualEndTime?.ToString("t").ToLowerInvariant().Contains(s) ?? false);
        }

        private static bool IsInSameWeek(DateTime a, DateTime reference)
        {
            var diff = a.Date.AddDays(-(int)((int)a.DayOfWeek + 6) % 7) - reference.Date.AddDays(-(int)((int)reference.DayOfWeek + 6) % 7);
            return diff.TotalDays >= 0 && diff.TotalDays < 7;
        }
    }
}
