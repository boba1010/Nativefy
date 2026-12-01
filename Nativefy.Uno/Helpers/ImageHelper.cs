using System.Collections.Concurrent;
using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Storage.Streams;

namespace Nativefy.Uno.Helpers;

public static class ImageHelper
{
    private static readonly Uri FallbackUri = new("ms-appx:///Assets/image.png");
    private static BitmapImage? _sharedFallback;

    public static readonly DependencyProperty AsyncSourceProperty =
        DependencyProperty.RegisterAttached(
            "AsyncSource",
            typeof(string),
            typeof(ImageHelper),
            new PropertyMetadata(null, OnAsyncSourceChanged));

    public static string? GetAsyncSource(DependencyObject obj) => (string?)obj.GetValue(AsyncSourceProperty);
    public static void SetAsyncSource(DependencyObject obj, string? value) => obj.SetValue(AsyncSourceProperty, value);

    public static readonly DependencyProperty DecodeWidthProperty =
        DependencyProperty.RegisterAttached(
            "DecodeWidth",
            typeof(int),
            typeof(ImageHelper),
            new PropertyMetadata(320));

    public static int GetDecodeWidth(DependencyObject obj) => (int)obj.GetValue(DecodeWidthProperty);
    public static void SetDecodeWidth(DependencyObject obj, int value) => obj.SetValue(DecodeWidthProperty, value);

    private static readonly HttpClient _http = new();
    private static readonly SemaphoreSlim _throttle = new(3);
    private static readonly ConcurrentDictionary<string, byte[]> _cache = new();

    private static BitmapImage GetFallbackImage() => _sharedFallback ??= new BitmapImage(FallbackUri);

    private static async void OnAsyncSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not Image image) return;

        if (e.NewValue is not string url || !Uri.TryCreate(url, UriKind.Absolute, out Uri? uri))
        {
            image.Source = GetFallbackImage();
            return;
        }

        int targetWidth = GetDecodeWidth(image);

#if !__ANDROID__
        image.Source = new BitmapImage(uri) { DecodePixelWidth = targetWidth };
#else
        image.Source = null;

        try
        {
            string cacheKey = $"{targetWidth}:{url}";
            if (!_cache.TryGetValue(cacheKey, out byte[]? resizedBytes))
            {
                byte[] rawBytes = await _http.GetByteArrayAsync(uri).ConfigureAwait(false);

                await _throttle.WaitAsync().ConfigureAwait(false);
                try
                {
                    resizedBytes = await Task.Run(() => DownsampleAndroid(rawBytes, targetWidth)).ConfigureAwait(false);
                    _cache[cacheKey] = resizedBytes;
                }
                finally
                {
                    _throttle.Release();
                }
            }

            image.DispatcherQueue.TryEnqueue(async () =>
            {
                if (GetAsyncSource(image) != url) return;

                using var stream = new InMemoryRandomAccessStream();
                await stream.WriteAsync(resizedBytes.AsBuffer());
                stream.Seek(0);

                var bmp = new BitmapImage();
                await bmp.SetSourceAsync(stream);
                image.Source = bmp;
            });
        }
        catch
        {
            image.DispatcherQueue.TryEnqueue(() =>
            {
                if (GetAsyncSource(image) == url)
                    image.Source = GetFallbackImage();
            });
        }
#endif
    }

#if __ANDROID__
    private static byte[] DownsampleAndroid(byte[] data, int maxWidth)
    {
        var opts = new Android.Graphics.BitmapFactory.Options { InJustDecodeBounds = true };
        Android.Graphics.BitmapFactory.DecodeByteArray(data, 0, data.Length, opts);

        int sampleSize = 1;
        while (opts.OutWidth / sampleSize > maxWidth * 2)
            sampleSize *= 2;

        opts.InJustDecodeBounds = false;
        opts.InSampleSize = sampleSize;

        using var bitmap = Android.Graphics.BitmapFactory.DecodeByteArray(data, 0, data.Length, opts)!;
        using var ms = new MemoryStream();
        bitmap.Compress(Android.Graphics.Bitmap.CompressFormat.Jpeg!, 85, ms);
        return ms.ToArray();
    }
#endif
}
