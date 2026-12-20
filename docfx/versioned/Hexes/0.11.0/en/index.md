# Akeldov.Math.Hexes

Akeldov.Math.Hexes provides hex-grid coordinates, layouts, topology, geometry, maps, pathfinding,
rasterization, polyhex processing, and weighted partitioning.

## New in 0.11.0

- Check [map bounds](concepts/hex-grid-model/topology.md) with `HexMapTopology.Contains` before accessing a cell by offset coordinates or flat index.
- Find every cell within a movement budget with [GetReachableArea](concepts/data-storage/maps/pathfinding/reachable-area.md). For a single cost map, use [entry costs](concepts/data-storage/maps/pathfinding/reachable-area-by-entry-cost.md) or [exit costs](concepts/data-storage/maps/pathfinding/reachable-area-by-exit-cost.md).

## Install

```powershell
dotnet add package Akeldov.Math.Hexes --version 0.11.0
```

## Highlights

- Fractional and integer QRS coordinates
- Pointy-top and flat-top layouts
- Boolean, integer, and floating-point maps with topology-only and spatial variants
- Cell-wise arithmetic, comparisons, range transforms, and Boolean morphology
- Layout-aware six-neighbor sampling, flood fill, component labeling, and distance transforms
- Perlin-noise generation and Gaussian blur
- Weighted pathfinding, rasterization, chromatization, and polyhex geometry
- [Binary stream and file serialization](how-to-guides/maps-and-topology/save-and-load-hex-maps.md) for all six map types

[View the package on NuGet](https://www.nuget.org/packages/Akeldov.Math.Hexes/)
