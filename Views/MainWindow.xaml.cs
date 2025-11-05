using System;
using System.Windows;
using System.Windows.Input;

namespace WorkTimeCalculator.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new ViewModels.MainViewModel();

            // Shortcuts
            var export = new RoutedCommand();
            export.InputGestures.Add(new KeyGesture(Key.S, ModifierKeys.Control));
            CommandBindings.Add(new CommandBinding(export, (_, __) =>
            {
                if (DataContext is WorkTimeCalculator.ViewModels.MainViewModel vm) vm.ExportCsvCommand.Execute(null);
            }));

            var settings = new RoutedCommand();
            settings.InputGestures.Add(new KeyGesture(Key.OemComma, ModifierKeys.Control));
            CommandBindings.Add(new CommandBinding(settings, (_, __) =>
            {
                if (DataContext is WorkTimeCalculator.ViewModels.MainViewModel vm) vm.OpenSettingsCommand.Execute(null);
            }));

            var calc = new RoutedCommand();
            calc.InputGestures.Add(new KeyGesture(Key.C, ModifierKeys.Control));
            CommandBindings.Add(new CommandBinding(calc, (_, __) =>
            {
                if (DataContext is WorkTimeCalculator.ViewModels.MainViewModel vm) vm.CalculateCommand.Execute(null);
            }));

            // Autofocus start time picker on load và đồng bộ ComboBox
            Loaded += MainWindow_Loaded;
        }

        private void ThemeToggle_Checked(object sender, RoutedEventArgs e)
        {
            if (DataContext is WorkTimeCalculator.ViewModels.MainViewModel vm)
                vm.ToggleThemeCommand.Execute(null);
        }

        private void HistoryButton_Click(object sender, RoutedEventArgs e)
        {
            // Keep single page; no tabs to switch. This button is informational in this layout.
            // If later switch to TabControl, handle selection here.
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is ViewModels.MainViewModel vm)
            {
                // Đồng bộ ComboBox với StartTimeSpan hiện tại
                SyncTimeComboBoxes(vm);
                
                // Focus vào ComboBox giờ
                if (HourComboBox != null)
                {
                    HourComboBox.Focus();
                }
            }
        }

        private void SyncTimeComboBoxes(ViewModels.MainViewModel vm)
        {
            try
            {
                var timeSpan = vm.StartTimeSpan;
                var hour = timeSpan.Hours;
                var minute = timeSpan.Minutes;
                var isPM = hour >= 12;
                var displayHour = hour == 0 ? 12 : (hour > 12 ? hour - 12 : hour);

                // Tìm và set SelectedHour
                if (HourComboBox != null)
                {
                    foreach (System.Windows.Controls.ComboBoxItem item in HourComboBox.Items)
                    {
                        if (item.Tag?.ToString() == displayHour.ToString())
                        {
                            HourComboBox.SelectedItem = item;
                            break;
                        }
                    }
                }

                // Tìm và set SelectedMinute (tìm gần nhất)
                if (MinuteComboBox != null)
                {
                    System.Windows.Controls.ComboBoxItem? closestItem = null;
                    int closestDiff = int.MaxValue;
                    
                    foreach (System.Windows.Controls.ComboBoxItem item in MinuteComboBox.Items)
                    {
                        if (int.TryParse(item.Tag?.ToString(), out int itemMinute))
                        {
                            int diff = Math.Abs(minute - itemMinute);
                            if (diff < closestDiff)
                            {
                                closestDiff = diff;
                                closestItem = item;
                            }
                        }
                    }
                    
                    if (closestItem != null)
                    {
                        MinuteComboBox.SelectedItem = closestItem;
                    }
                }

                // Set AM/PM
                if (AmPmComboBox != null)
                {
                    foreach (System.Windows.Controls.ComboBoxItem item in AmPmComboBox.Items)
                    {
                        if (item.Tag?.ToString() == (isPM ? "PM" : "AM"))
                        {
                            AmPmComboBox.SelectedItem = item;
                            break;
                        }
                    }
                }
            }
            catch { }
        }
    }
}
