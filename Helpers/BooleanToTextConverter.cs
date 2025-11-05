using System;
using System.Globalization;
using System.Windows.Data;

namespace WorkTimeCalculator.Helpers
{
    public class BooleanToTextConverter : IValueConverter
    {
        // ConverterParameter expected pattern: "TrueText|FalseText"
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var parts = (parameter as string)?.Split('|');
            var trueText = parts != null && parts.Length > 0 ? parts[0] : "On";
            var falseText = parts != null && parts.Length > 1 ? parts[1] : "Off";
            bool b = value is bool bv && bv;
            return b ? trueText : falseText;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => Binding.DoNothing;
    }
}
