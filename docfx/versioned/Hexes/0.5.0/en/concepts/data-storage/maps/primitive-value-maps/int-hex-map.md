# IntHexMap

Use an integer map for counts, movement costs, or terrain labels. A comparison with a threshold produces a Boolean mask with one result per hex.

```csharp
using Akeldov.Math.Hexes;

var topology = new HexMapTopology(3, 1, Layout.OddR);
var cost = new IntHexMap(topology, new[] { 2, 5, 3 });
BoolHexMap affordable = cost <= 3;
```

The mask contains `true`, `false`, `true` in row order. To select cells by a set of labels, use `ToValueMask`. To find the range of costs in one pass, use `GetMinMax`.

Spatial variant — [SpatialIntHexMap](spatial-int-hex-map.md).

API — <xref:Akeldov.Math.Hexes.IntHexMap>.
