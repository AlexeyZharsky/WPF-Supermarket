using System;
using System.Globalization;
using System.IO;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace Supermarket.MVVM.Converters;

public class ImagePathConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        string imagePath;
        
        if (value is not string path || string.IsNullOrWhiteSpace(path))
        {
            imagePath = GetDefaultImagePath();
        }
        else
        {
            var basePath = AppDomain.CurrentDomain.BaseDirectory;
            var imagesPath = Path.Combine(basePath, "images", path);
            
            if (File.Exists(imagesPath))
            {
                imagePath = imagesPath;
            }
            else
            {
                imagePath = GetDefaultImagePath();
            }
        }

        try
        {
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = new Uri(imagePath, UriKind.Absolute);
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.EndInit();
            return bitmap;
        }
        catch
        {
            return new BitmapImage();
        }
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }

    private string GetDefaultImagePath()
    {
        var basePath = AppDomain.CurrentDomain.BaseDirectory;
        return Path.Combine(basePath, "images", "default.jpg");
    }
}

