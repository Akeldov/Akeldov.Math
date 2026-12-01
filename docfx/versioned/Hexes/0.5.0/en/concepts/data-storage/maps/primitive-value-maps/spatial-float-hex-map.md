# SpatialFloatHexMap

Use a spatial floating-point map for a measured field whose samples have world-space positions. Each hex stores one `float`. A threshold selects samples while preserving their placement.

```csharp
using Akeldov.Math.Hexes;
using Akeldov.Math.Hexes.Geometry;

var topology = new HexMapTopology(3, 1, Layout.OddR);
var geometry = new HexMapGeometry(topology, radius: 2f);
var elevation = new SpatialFloatHexMap(geometry, new[] { 1.5f, 2f, 4.5f });
SpatialBoolHexMap flooded = elevation <= 2f;
```

The first two hexes are at or below the water level. To pass the field to code that takes `SpatialHexMap<float>`, use the implicit conversion. Both views share the same geometry and backing array.

Topology-only variant — [FloatHexMap](float-hex-map.md).

API — <xref:Akeldov.Math.Hexes.SpatialFloatHexMap>.
