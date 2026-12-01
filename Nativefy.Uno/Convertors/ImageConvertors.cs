using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media.Imaging;

namespace Nativefy.Uno.Convertors;

public sealed partial class ImageUrlFallbackConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is string url && Uri.TryCreate(url, UriKind.Absolute, out Uri? uri))
            return new BitmapImage(uri);

        return new BitmapImage(new Uri("ms-appx:///Assets/image.png"));
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
        => throw new NotImplementedException();
}
