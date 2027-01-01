using Avalonia;
using Avalonia.Media;
using Mochi.UI.Controls;

namespace Mochi.UI.Hosting.Avalonia;

/// <summary>
/// Theme-independent vector glyphs in a centered 24x24 grid. Using geometry
/// instead of Unicode font characters keeps icons crisp, aligned and identical
/// across platforms.
/// </summary>
internal static class MochiGlyphs
{
    public static Geometry For(IconKind kind) => kind switch
    {
        IconKind.Add => Create(
            Rect(11, 4, 2, 16),
            Rect(4, 11, 16, 2)),
        IconKind.Close => Create(
            [(6, 5), (12, 11), (18, 5), (20, 7), (14, 12), (20, 17), (18, 19), (12, 13), (6, 19), (4, 17), (10, 12), (4, 7)]),
        IconKind.Menu => Create(
            Rect(3, 5, 18, 2),
            Rect(3, 11, 18, 2),
            Rect(3, 17, 18, 2)),
        IconKind.Settings => Create(
            Gear(),
            Circle(12, 12, 4.5, 16)),
        IconKind.Visibility => Create(
            Eye(),
            Circle(12, 12, 3, 12)),
        IconKind.VisibilityOff => Create(
            Eye(),
            Circle(12, 12, 3, 12),
            [(3, 3), (5, 3), (21, 19), (19, 21)]),
        IconKind.Home => Create(
            [(12, 3), (22, 11), (20, 13), (18, 11.4), (18, 20), (14, 20), (14, 14), (10, 14), (10, 20), (6, 20), (6, 11.4), (4, 13), (2, 11)]),
        IconKind.Search => Create(
            Circle(10.5, 10.5, 7, 16),
            Circle(10.5, 10.5, 5, 16),
            [(15, 15), (16.4, 13.6), (22, 19.2), (20.6, 20.6)]),
        IconKind.ArrowBack => Create(
            [(15, 4), (17, 6), (10, 12), (17, 18), (15, 20), (6, 12)]),
        IconKind.More => Create(
            Circle(5, 12, 1.8, 10),
            Circle(12, 12, 1.8, 10),
            Circle(19, 12, 1.8, 10)),
        _ => Create(Circle(12, 12, 2, 10))
    };

    private static Geometry Create(params (double X, double Y)[][] figures)
    {
        var geometry = new PathGeometry { FillRule = FillRule.EvenOdd };
        foreach (var figure in figures)
        {
            if (figure.Length == 0)
            {
                continue;
            }

            var pathFigure = new PathFigure
            {
                StartPoint = new Point(figure[0].X, figure[0].Y),
                IsClosed = true
            };
            pathFigure.Segments ??= [];
            for (var i = 1; i < figure.Length; i++)
            {
                pathFigure.Segments.Add(
                    new LineSegment { Point = new Point(figure[i].X, figure[i].Y) });
            }

            geometry.Figures ??= [];
            geometry.Figures.Add(pathFigure);
        }

        return geometry;
    }

    private static (double X, double Y)[] Rect(double x, double y, double w, double h) =>
        [(x, y), (x + w, y), (x + w, y + h), (x, y + h)];

    private static (double X, double Y)[] Circle(double cx, double cy, double r, int steps)
    {
        var points = new (double X, double Y)[steps];
        for (var i = 0; i < steps; i++)
        {
            var angle = 2 * Math.PI * i / steps;
            points[i] = (cx + r * Math.Cos(angle), cy + r * Math.Sin(angle));
        }

        return points;
    }

    private static (double X, double Y)[] Eye() =>
        [(12, 5), (18, 7.2), (22.5, 12), (18, 16.8), (12, 19), (6, 16.8), (1.5, 12), (6, 7.2)];

    private static (double X, double Y)[] Gear()
    {
        var points = new List<(double X, double Y)>();
        for (var i = 0; i < 16; i++)
        {
            var angle = 2 * Math.PI * i / 16 - Math.PI / 2;
            var radius = i % 2 == 0 ? 10.5 : 8.2;
            points.Add((12 + radius * Math.Cos(angle), 12 + radius * Math.Sin(angle)));
        }

        return points.ToArray();
    }
}
