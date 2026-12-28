using Android.Content;
using Android.Graphics;
using Android.Graphics.Drawables;
using Android.Views;
using Android.Widget;
using System;
using AndroidCanvas = Android.Graphics.Canvas;

namespace Nativefy.Avalonia.Playback;

internal static class VideoOverlayIcons
{
    public static ImageButton CreateCircleButton(
        Context context,
        Action<AndroidCanvas, Paint, float> drawIcon,
        int sizeDp)
    {
        var density = context.Resources!.DisplayMetrics!.Density;
        var px = (int)(sizeDp * density);

        var bg = new GradientDrawable();
        bg.SetShape(ShapeType.Oval);
        bg.SetColor(Color.Argb(150, 16, 16, 16));
        bg.SetStroke((int)(1 * density), Color.Argb(50, 255, 255, 255));

        var btn = new ImageButton(context)
        {
            Background = bg,
            LayoutParameters = new ViewGroup.LayoutParams(px, px)
        };
        btn.SetPadding(0, 0, 0, 0);
        btn.SetScaleType(ImageView.ScaleType.FitXy);
        btn.SetImageDrawable(new VectorIconDrawable(drawIcon));
        return btn;
    }

    public static void DrawPlay(AndroidCanvas c, Paint p, float s)
    {
        p.SetStyle(Paint.Style.Fill);
        using var path = new Path();
        path.MoveTo(s * 0.39f, s * 0.30f);
        path.LineTo(s * 0.70f, s * 0.50f);
        path.LineTo(s * 0.39f, s * 0.70f);
        path.Close();
        c.DrawPath(path, p);
    }

    public static void DrawPause(AndroidCanvas c, Paint p, float s)
    {
        p.SetStyle(Paint.Style.Fill);
        var r = s * 0.04f;
        c.DrawRoundRect(s * 0.35f, s * 0.31f, s * 0.45f, s * 0.69f, r, r, p);
        c.DrawRoundRect(s * 0.55f, s * 0.31f, s * 0.65f, s * 0.69f, r, r, p);
    }

    public static void DrawPrevious(AndroidCanvas c, Paint p, float s)
    {
        p.SetStyle(Paint.Style.Fill);
        c.DrawRect(s * 0.31f, s * 0.32f, s * 0.37f, s * 0.68f, p);
        using var path = new Path();
        path.MoveTo(s * 0.67f, s * 0.32f);
        path.LineTo(s * 0.41f, s * 0.50f);
        path.LineTo(s * 0.67f, s * 0.68f);
        path.Close();
        c.DrawPath(path, p);
    }

    public static void DrawNext(AndroidCanvas c, Paint p, float s)
    {
        p.SetStyle(Paint.Style.Fill);
        c.DrawRect(s * 0.63f, s * 0.32f, s * 0.69f, s * 0.68f, p);
        using var path = new Path();
        path.MoveTo(s * 0.33f, s * 0.32f);
        path.LineTo(s * 0.59f, s * 0.50f);
        path.LineTo(s * 0.33f, s * 0.68f);
        path.Close();
        c.DrawPath(path, p);
    }

    public static void DrawClose(AndroidCanvas c, Paint p, float s)
    {
        p.SetStyle(Paint.Style.Stroke);
        p.StrokeWidth = s * 0.075f;
        p.StrokeCap = Paint.Cap.Round;
        c.DrawLine(s * 0.34f, s * 0.34f, s * 0.66f, s * 0.66f, p);
        c.DrawLine(s * 0.66f, s * 0.34f, s * 0.34f, s * 0.66f, p);
    }

    public static void DrawExpand(AndroidCanvas c, Paint p, float s)
    {
        p.SetStyle(Paint.Style.Stroke);
        p.StrokeWidth = s * 0.075f;
        p.StrokeCap = Paint.Cap.Round;
        p.StrokeJoin = Paint.Join.Round;

        using var path = new Path();
        path.MoveTo(s * 0.31f, s * 0.46f);
        path.LineTo(s * 0.31f, s * 0.31f);
        path.LineTo(s * 0.46f, s * 0.31f);

        path.MoveTo(s * 0.69f, s * 0.54f);
        path.LineTo(s * 0.69f, s * 0.69f);
        path.LineTo(s * 0.54f, s * 0.69f);
        c.DrawPath(path, p);
    }

    public static void DrawCollapse(AndroidCanvas c, Paint p, float s)
    {
        p.SetStyle(Paint.Style.Stroke);
        p.StrokeWidth = s * 0.075f;
        p.StrokeCap = Paint.Cap.Round;
        p.StrokeJoin = Paint.Join.Round;

        using var path = new Path();
        path.MoveTo(s * 0.45f, s * 0.30f);
        path.LineTo(s * 0.45f, s * 0.45f);
        path.LineTo(s * 0.30f, s * 0.45f);

        path.MoveTo(s * 0.55f, s * 0.70f);
        path.LineTo(s * 0.55f, s * 0.55f);
        path.LineTo(s * 0.70f, s * 0.55f);
        c.DrawPath(path, p);
    }

    private sealed class VectorIconDrawable(Action<AndroidCanvas, Paint, float> draw) : Drawable
    {
        private readonly Paint _paint = new(PaintFlags.AntiAlias) { Color = Color.White };

        public override int Opacity => (int)Format.Translucent;
        public override void SetAlpha(int alpha) => _paint.Alpha = alpha;
        public override void SetColorFilter(ColorFilter? colorFilter) => _paint.SetColorFilter(colorFilter);

        public override void Draw(AndroidCanvas canvas)
        {
            var size = Math.Min(Bounds.Width(), Bounds.Height());
            if (size <= 0) return;

            canvas.Save();
            canvas.Translate(Bounds.Left, Bounds.Top);
            draw(canvas, _paint, size);
            canvas.Restore();
        }
    }
}