using Nativefy.Shared.Models.Media;
using System;

namespace Nativefy.Avalonia.Models;

public sealed record PlaybackItem(string AudioUrl, string VideoUrl, MediaItem Metadata);
