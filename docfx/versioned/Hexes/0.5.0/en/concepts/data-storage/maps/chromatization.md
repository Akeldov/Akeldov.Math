# Chromatization

Chromatization assigns every hex index one of three classes: `0`, `1`, or `2`. This is a proper
coloring of the lattice: any two hexes that share an edge receive different classes, and the
three hexes incident to one vertex contain all three classes.

A class depends only on logical index and layout. Map values, finite map boundaries, hex radius,
and world-space origin do not affect it. The same classification can therefore drive independent
map passes and provide stable component order during interpolation.

## The Three-Color Invariant

In QRS coordinates, the class can be expressed as a remainder normalized modulo `3`:

```text
OddR and EvenR: class = mod3(Q - R)
OddQ and EvenQ: class = mod3(R - Q)
```

Here, `mod3` always returns `0`, `1`, or `2`, including for negative coordinates. Application
code does not need to reproduce this formula: the extension methods account for layout and work
directly with row-and-column indices.

<xref:Akeldov.Math.Hexes.Chromatization.VectorXYIntExtensions> provides:

- `GetChromaticClass(layout)` for any supported layout;
- `GetOddRChromaticClass()`, `GetEvenRChromaticClass()`, `GetOddQChromaticClass()`, and
  `GetEvenQChromaticClass()` for code whose layout is already known.

Passing a `Layout` value outside the four supported alternatives causes
`ArgumentOutOfRangeException`.

## One Index and a Class Map

Compute a class directly for a one-off query. When classes are read repeatedly across a finite
map, create <xref:Akeldov.Math.Hexes.Chromatization.ChromaticIndexMap>:

```csharp
using Akeldov.Math.Hexes;
using Akeldov.Math.Hexes.Chromatization;
using Akeldov.Math.Spatial2D;

var topology = new HexMapTopology(
    width: 4,
    height: 3,
    layout: Layout.OddR);

var index = new VectorXYInt(2, 1);
int computedClass = index.GetChromaticClass(topology.Layout);

var classes = new ChromaticIndexMap(topology);
byte storedClass = classes[index];

// computedClass == storedClass
```

`ChromaticIndexMap` precomputes one byte per cell and implements the read-only
`ISpatialHexMap<byte>` contract. Its <xref:Akeldov.Math.Hexes.Geometry.HexMapGeometry> constructor
retains the supplied geometry. The topology-only constructor creates unit-radius geometry. In
both cases, the classes themselves depend only on resolution and layout.

## When to Use Classes

- Process one class per pass when cells modified together must not share an edge.
- Use `ChromaticIndexMap` for visualization or repeated queries over a finite map.

The three-color invariant only guarantees that cells in one class are not direct edge neighbors.
If an operation affects cells beyond an immediate edge neighbor, chromatization alone may not be
sufficient for an independent parallel pass.

See [ChromaticIndexMap](chromatic-index-map.md) for class storage and [raster chromatization](../rasters/chromatization.md) for sampling classes and interpolation weights.
