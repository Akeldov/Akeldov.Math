using System.Text;
using Akeldov.Math.Hexes;
using Akeldov.Math.Hexes.Geometry;
using Akeldov.Math.Spatial2D;

// All fills are supplied by the example from a returned map. Overlays use world coordinates.
sealed class Figure
{
    internal const string Ink = "#203a46";
    private readonly StringBuilder svg = new();

    public Figure(int width, int height)
    {
        Add($"<svg xmlns='http://www.w3.org/2000/svg' width='{width}' height='{height}' viewBox='0 0 {width} {height}' font-family='Segoe UI, sans-serif' text-anchor='middle' fill='{Ink}'>");
        Add("<desc>Generated from Akeldov.Math.Hexes 0.10.0 by docfx/examples/SpacePartitioning.</desc>");
        Add("<defs><pattern id='null' width='6' height='6' patternUnits='userSpaceOnUse'><rect width='6' height='6' fill='#f1f2f3'/><path d='M-1 1l2 -2M0 6l6 -6M5 7l2 -2' stroke='#a1aab1'/></pattern></defs>");
        Add($"<rect width='{width}' height='{height}' rx='10' fill='#f8fafb'/>");
    }

    public static string Color(int? id) => id switch
    {
        0 or 7 => "#75bcb0",
        1 or 42 => "#edbc80",
        99 => "#9c9ccf",
        null => "url(#null)",
        _ => throw new ArgumentOutOfRangeException(nameof(id))
    };

    public void Add(string element) => svg.AppendLine(element);
    public void Label(int x, int y, string text) =>
        Add($"<text x='{x}' y='{y}' font-size='15' font-weight='600'>{text}</text>");

    public void Count(int x, int y, int id, int count)
    {
        Add($"<circle cx='{x - 15}' cy='{y}' r='6' fill='{Color(id)}' stroke='{Ink}'/>");
        Label(x + 6, y + 5, count.ToString());
    }

    public MapPanel Map(HexCenterMap centers, int x, int y, double scale, Func<VectorXYInt, string> fill)
    {
        var panel = new MapPanel(this, centers, x, y, scale);
        foreach (var index in panel.Indices())
            panel.Hex(index, fill(index), "#f8fafb", 0.8);
        return panel;
    }

    public void Save(string directory, string name) =>
        File.WriteAllText(Path.Combine(directory, name + ".svg"), svg.ToString() + "</svg>\n");
}

sealed class MapPanel(Figure figure, HexCenterMap centers, int x, int y, double scale)
{
    public IEnumerable<VectorXYInt> Indices()
    {
        for (int row = 0; row < centers.Topology.Resolution.Y; row++)
        for (int col = 0; col < centers.Topology.Resolution.X; col++)
            yield return new VectorXYInt(col, row);
    }

    private VectorXY[] Vertices(VectorXYInt index)
    {
        var center = centers[index];
        return new VectorXY(center.X, center.Y).GetHexVertices(centers.Geometry.Radius, centers.Topology.Layout);
    }

    private string Screen(VectorXY point) => $"{x + scale * point.X:0.##},{y + scale * point.Y:0.##}";

    public void Hex(VectorXYInt index, string fill, string stroke, double width)
    {
        string points = string.Join(" ", Vertices(index).Select(Screen));
        figure.Add($"<polygon points='{points}' fill='{fill}' stroke='{stroke}' stroke-width='{width}' stroke-linejoin='round'/>");
    }

    public void Outline(VectorXYInt index) => Hex(index, "none", Figure.Ink, 2);

    public void CenterDots()
    {
        foreach (var index in Indices())
        {
            var center = centers[index];
            figure.Add($"<circle cx='{x + scale * center.X:0.##}' cy='{y + scale * center.Y:0.##}' r='2' fill='{Figure.Ink}'/>");
        }
    }

    public void Line(float x1, float y1, float x2, float y2, bool dashed = false)
    {
        string dash = dashed ? " stroke-dasharray='5 4'" : "";
        figure.Add($"<path d='M{Screen(new(x1, y1))} L{Screen(new(x2, y2))}' stroke='{Figure.Ink}' stroke-width='2.5'{dash}/>");
    }

    public void RegionBoundary(IHexMap<int?> regions)
    {
        var edges = new Dictionary<(string, string), int>();
        foreach (var index in Indices())
        {
            if (regions[index] is not int region)
                continue;
            var corners = Vertices(index);
            for (int side = 0; side < corners.Length; side++)
            {
                var a = corners[side];
                var b = corners[(side + 1) % corners.Length];
                string p = Screen(a), q = Screen(b);
                var key = string.CompareOrdinal(p, q) < 0 ? (p, q) : (q, p);
                if (edges.TryGetValue(key, out int neighbor) && neighbor != region)
                    Line(a.X, a.Y, b.X, b.Y);
                edges[key] = region;
            }
        }
    }

    public void Ring(VectorXYInt index)
    {
        var center = centers[index];
        figure.Add($"<circle cx='{x + scale * center.X:0.##}' cy='{y + scale * center.Y:0.##}' r='6' fill='none' stroke='{Figure.Ink}' stroke-width='2.5'/>");
    }

    public void Site(PointXY site, string label)
    {
        double cx = x + scale * site.X, cy = y + scale * site.Y;
        figure.Add($"<circle cx='{cx:0.##}' cy='{cy:0.##}' r='9' fill='{Figure.Ink}'/>");
        figure.Add($"<text x='{cx:0.##}' y='{cy + 4:0.##}' fill='white' font-size='12' font-weight='700'>{label}</text>");
    }
}
