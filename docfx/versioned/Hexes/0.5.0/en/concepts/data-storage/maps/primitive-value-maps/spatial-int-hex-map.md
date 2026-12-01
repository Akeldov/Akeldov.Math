# SpatialIntHexMap

Use a spatial integer map for counts or costs tied to a particular grid placement. Cell-wise arithmetic retains that placement, as do masks produced by numeric comparisons.

```csharp
using Akeldov.Math.Hexes;
using Akeldov.Math.Hexes.Geometry;

var topology = new HexMapTopology(3, 1, Layout.OddR);
var geometry = new HexMapGeometry(topology, radius: 2f);
var cost = new SpatialIntHexMap(geometry, new[] { 1, 3, 5 });
SpatialIntHexMap roundTrip = cost * 2;
SpatialBoolHexMap withinBudget = roundTrip <= 6;
```

The first two hexes fit the budget. Both results retain `cost.Geometry`, so the mask can be drawn at the same location as the costs.

Topology-only variant — [IntHexMap](int-hex-map.md).

API — <xref:Akeldov.Math.Hexes.SpatialIntHexMap>.
