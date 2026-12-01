# Primitive Value Maps

Choose a map by the value stored in each hex. Use the spatial variant when the values need a world-space origin and hex radius, for example to draw an elevation field over terrain.

| Cell value | Topology only | With geometry |
|---|---|---|
| `bool` | [BoolHexMap](primitive-value-maps/bool-hex-map.md) | [SpatialBoolHexMap](primitive-value-maps/spatial-bool-hex-map.md) |
| `int` | [IntHexMap](primitive-value-maps/int-hex-map.md) | [SpatialIntHexMap](primitive-value-maps/spatial-int-hex-map.md) |
| `float` | [FloatHexMap](primitive-value-maps/float-hex-map.md) | [SpatialFloatHexMap](primitive-value-maps/spatial-float-hex-map.md) |

The constructor that takes an array uses it as backing storage. Supply one value per cell in row-major order. Clone the array first if you need the map to have its own copy.

[Examples of cell-wise operations](../../../how-to-guides/maps-and-topology/use-specialized-hex-maps.md).
