# Raster Chromatization

Each raster cell samples three hexes at the vertex nearest its center. Their [chromatic classes](../maps/chromatization.md) give interpolation channels a consistent order across the sampling grid.

## Geometric Triplet Order

Three hexes meet at each grid vertex. A regular
<xref:Akeldov.Math.Hexes.Topology.Triplet`1> stores them in geometric order:

- `Main` is the hex containing the sample point;
- `Left` and `Right` are its two neighbors at the nearest vertex.

`GetChromaticTriplet(layout)` converts a `Triplet<VectorXYInt>` into `Triplet<byte>` while
preserving this order. `Main`, `Left`, and `Right` become the class numbers of the corresponding
hexes. Because the three hexes are pairwise adjacent, the triplet contains `0`, `1`, and `2`, but
their positions depend on the selected vertex.

Do not treat `Main` as class `0`, `Left` as class `1`, or `Right` as class `2`.

## Chromatic Order

<xref:Akeldov.Math.Hexes.Topology.ChromaticTriplet`1> has a different contract. `Index0`,
`Index1`, and `Index2` correspond to classes `0`, `1`, and `2` regardless of the geometric
positions of the hexes. This order lets one channel consistently represent one chromatic class.

The distinction is especially important for barycentric weights:

| Raster type | Value | Order |
|---|---|---|
| <xref:Akeldov.Math.Hexes.Topology.ChromaticIndexTripletRaster> | `Triplet<byte>` | Hex classes in `Main`, `Left`, `Right` order |
| <xref:Akeldov.Math.Hexes.Topology.ChromaticIndexPartialTripletRaster> | `PartialTriplet<byte>` | The same geometric order with presence flags |
| <xref:Akeldov.Math.Hexes.Topology.ChromaticBarycentricTripletRaster> | `ChromaticTriplet<float>` | Weights reordered as `Index0`, `Index1`, `Index2` |
| <xref:Akeldov.Math.Hexes.Topology.ChromaticBarycentricPartialTripletRaster> | `PartialChromaticTriplet<float>` | The same weights with presence flags for each class |

For each raster cell, the algorithm uses the point at its center, finds the containing hex and
that hex's nearest vertex, and selects the containing hex plus the two neighbors incident to that
vertex. `SourceHexMapGeometry` defines the source grid, while `Geometry` and `Resolution` define
the separate sampling grid.

## Complete and Partial Rasters

Complete rasters extend the logical hex lattice beyond the finite map boundary. Every external
index still has a defined class, and barycentric coordinates can be calculated for a complete
triplet. Such an index cannot, however, be used safely to access a bounded value map.

Partial rasters compare every position with the source topology and retain a presence mask:

- `PartialTriplet<byte>` uses `HasMain`, `HasLeft`, and `HasRight`;
- `PartialChromaticTriplet<float>` uses `HasIndex0`, `HasIndex1`, and `HasIndex2`.

Check these flags before reading the corresponding value from another finite map. The stored
content of an absent position is not a substitute for its mask.

A raster can be constructed from only `HexMapGeometry` to cover the map automatically, or it can
receive a separate `RasterGeometry` for a specific sampling origin, size, and resolution. Source
map dimensions and raster resolution must be positive.

See [Neighborhood Values](../neighborhood-values.md) for triplet types and [Rasters](../rasters.md) for sampling geometry.
