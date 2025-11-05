using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace WorkTimeCalculator.Views.Controls
{
    public partial class TimePickerControl : UserControl
    {
        public ObservableCollection<int> Hours { get; } = new();
        public ObservableCollection<int> Minutes { get; } = new();

        public TimePickerControl()
        {
            InitializeComponent();
            for (int h = 0; h < 24; h++) Hours.Add(h);
            for (int m = 0; m < 60; m++) Minutes.Add(m);
            SelectedHour = 8;
            SelectedMinute = 0;
        }

        public static readonly DependencyProperty SelectedTimeSpanProperty =
            DependencyProperty.Register(nameof(SelectedTimeSpan), typeof(TimeSpan), typeof(TimePickerControl),
                new FrameworkPropertyMetadata(default(TimeSpan), FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnSelectedTimeSpanChanged));

        public TimeSpan SelectedTimeSpan
        {
            get => (TimeSpan)GetValue(SelectedTimeSpanProperty);
            set => SetValue(SelectedTimeSpanProperty, value);
        }

        private static void OnSelectedTimeSpanChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var c = (TimePickerControl)d;
            var ts = (TimeSpan)e.NewValue;
            if (ts.TotalHours >= 0)
            {
                c._isInternalUpdate = true;
                c.SelectedHour = ts.Hours;
                c.SelectedMinute = ts.Minutes;
                c._isInternalUpdate = false;
            }
        }

        private bool _isInternalUpdate = false;

        public int SelectedHour
        {
            get { return (int)GetValue(SelectedHourProperty); }
            set { SetValue(SelectedHourProperty, value); }
        }
        public static readonly DependencyProperty SelectedHourProperty =
            DependencyProperty.Register(nameof(SelectedHour), typeof(int), typeof(TimePickerControl),
                new PropertyMetadata(8, (d, e) => ((TimePickerControl)d).UpdateSelectedTime()));

        public int SelectedMinute
        {
            get { return (int)GetValue(SelectedMinuteProperty); }
            set { SetValue(SelectedMinuteProperty, value); }
        }
        public static readonly DependencyProperty SelectedMinuteProperty =
            DependencyProperty.Register(nameof(SelectedMinute), typeof(int), typeof(TimePickerControl),
                new PropertyMetadata(0, (d, e) => ((TimePickerControl)d).UpdateSelectedTime()));

        private void UpdateSelectedTime()
        {
            if (_isInternalUpdate) return;
            if (SelectedHour < 0 || SelectedHour > 23) return;
            if (SelectedMinute < 0 || SelectedMinute > 59) return;
            SelectedTimeSpan = new TimeSpan(SelectedHour, SelectedMinute, 0);
        }
    }
}
