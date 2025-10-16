using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace DroneControl.App.Base
{
    public class RelativePathConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string imagePath)
            {
                // 将相对路径转换为绝对路径
                string absolutePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, imagePath);
                return new Uri(absolutePath, UriKind.Absolute);
            }
            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}
