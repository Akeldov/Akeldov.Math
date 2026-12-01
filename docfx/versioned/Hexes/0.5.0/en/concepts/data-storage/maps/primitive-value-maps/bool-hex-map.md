# BoolHexMap

Use a Boolean mask to record which hexes satisfy a condition, such as whether a cell is blocked. A new mask starts with `false` in every cell.

```csharp
using Akeldov.Math.Hexes;

var topology = new HexMapTopology(3, 1, Layout.OddR);
var blocked = new BoolHexMap(topology);
blocked[1] = true;
BoolHexMap allowed = !blocked;
```

`allowed[1]` is `false`. Combine two masks on the same topology with `&` for intersection, `|` for union, or `^` for exclusive OR. Each operator produces a new mask.

Spatial variant — [SpatialBoolHexMap](spatial-bool-hex-map.md).

API — <xref:Akeldov.Math.Hexes.BoolHexMap>.
