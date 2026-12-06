using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace BytePC.UI;

/// <summary>
/// BytePC mark: a chamfered monitor showing the 2×2 checkerboard from the splash screen, on a stand, with a
/// row of keys below, drawn on a 32x32 grid like the ByteOracle eye. The app icon is the same picture
/// (packaging/icon).
/// </summary>
public sealed class LogoMark : Control
{
    public LogoMark()
    {
        Width = 28;
        Height = 28;
    }

    public override void Render(DrawingContext ctx)
    {
        double s = Math.Min(Bounds.Width, Bounds.Height) / 32;
        using var _ = ctx.PushTransform(Matrix.CreateScale(s, s));

        ctx.DrawGeometry(null, new Pen(Tokens.Accent, 1.8, lineJoin: PenLineJoin.Miter), Tokens.Chamfer(new Rect(3, 3, 26, 18), 4));

        // The screen: a checkerboard of 2×2 squares, 8 pixels by 4.
        for (int y = 0; y < 4; y++)
            for (int x = 0; x < 8; x++)
                if ((x >> 1 & 1) == (y >> 1 & 1))
                    ctx.FillRectangle(Tokens.Accent, new Rect(7 + x * 2.3, 7.4 + y * 2.3, 1.7, 1.7));

        var stand = new Pen(Tokens.Accent, 1.6);
        ctx.DrawLine(stand, new Point(16, 21.5), new Point(16, 24));
        ctx.DrawLine(stand, new Point(12, 24.5), new Point(20, 24.5));

        var keys = new Pen(Tokens.AccentBlue, 1.6);
        foreach (var x in new[] { 6.5, 11.5, 16.5, 21.5 })
            ctx.DrawLine(keys, new Point(x, 28.5), new Point(x + 4, 28.5));
    }
}
