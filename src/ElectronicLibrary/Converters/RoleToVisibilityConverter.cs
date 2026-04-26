using System.Globalization;
using System.Windows;
using System.Windows.Data;
using ElectronicLibrary.Models;

namespace ElectronicLibrary.Converters;

public sealed class RoleToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not UserRole currentRole || parameter is not string requiredRoleName)
        {
            return Visibility.Collapsed;
        }

        return Enum.TryParse<UserRole>(requiredRoleName, out var requiredRole) && currentRole >= requiredRole
            ? Visibility.Visible
            : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
