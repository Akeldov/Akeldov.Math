# FloatHexMap

Use a floating-point map for measurements such as elevation or temperature. `Rescale` maps the lowest and highest values to a requested interval and scales intermediate values proportionally.

```csharp
using Akeldov.Math.Hexes;

var topology = new HexMapTopology(3, 1, Layout.OddR);
var elevation = new FloatHexMap(topology, new[] { 100f, 150f, 200f });
FloatHexMap normalized = elevation.Rescale(0f, 1f);
```

The resulting heights are `0f`, `0.5f`, and `1f`. For a constant field, `Rescale` fills the result with the requested lower bound.

Spatial variant — [SpatialFloatHexMap](spatial-float-hex-map.md).

API — <xref:Akeldov.Math.Hexes.FloatHexMap>.
