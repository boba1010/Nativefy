using Nativefy.Avalonia.Models;
using System.Collections.Generic;

namespace Nativefy.Avalonia.Playback;

public sealed class PlaybackQueue
{
    public List<PlaybackItem> Items { get; } = [];
    public bool AutoRepeatEnabled { get; set; }
    public bool ShuffleEnabled { get; set; }
}