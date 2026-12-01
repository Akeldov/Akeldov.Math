# SpatialBoolHexMap

Use a spatial Boolean mask when selected cells need a position in world space. Its `Geometry` records the grid layout, origin, and hex radius.

```csharp
using Akeldov.Math.Hexes;
using Akeldov.Math.Hexes.Geometry;

var topology = new HexMapTopology(3, 1, Layout.OddR);
var geometry = new HexMapGeometry(topology, radius: 2f);
var obstacles = new SpatialBoolHexMap(geometry);
obstacles[1] = true;
SpatialBoolHexMap clearance = obstacles.Dilate();
```

`clearance` marks the obstacle and its neighbors inside the grid. The new mask retains the same geometry, so its cells line up with the original obstacles.

Topology-only variant — [BoolHexMap](bool-hex-map.md).

API — <xref:Akeldov.Math.Hexes.SpatialBoolHexMap>.
