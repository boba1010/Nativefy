using Avalonia.Controls;
using Nativefy.Avalonia.Playback;
using System;

namespace Nativefy.Avalonia.Android;

public sealed class AndroidVideoSurfaceFactory : IVideoSurfaceFactory
{
    public Control CreateVideoView(IMediaPlayer backend, bool useController = false)
    {
        if (backend is not ExoPlayerMediaPlayer exoBackend)
            throw new InvalidOperationException("Expected an ExoPlayerBackend instance on Android.");

        return new AndroidVideoHost(exoBackend, false);
    }
}