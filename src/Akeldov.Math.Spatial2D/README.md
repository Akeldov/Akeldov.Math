# Akeldov.Math.Spatial2D

Akeldov.Math.Spatial2D is a .NET library for practical two-dimensional geometry, vector math, contours, regions, rasterization, spatial sampling, partitioning, and influence field utilities.

## Features

The library is organized around practical 2D geometry workflows.

### Core Geometry

- Point and vector types: `PointXY`, `VectorXY`, and `VectorXYInt`.
- Vector math helpers for distance, transformations, rounding, scaling, and serialization.
- Linear and circular curve primitives, including parameterized lines, segments, arcs, and paths.
- Quadratic, cubic, and arbitrary-degree Bézier curves.
- Projection, distance, intersection, angle, contour, and centroid helpers.

### Boundaries and Areas

- Closed contours made from bounded parameterized curves, including circular and rectangular contours.
- Filled regions with holes and nested contours.
- Axis-aligned, oriented, and normalized rectangle primitives.
- Contour smoothing and corner filleting helpers.
- Signed point-distance contracts for contours and regions.

### Rasterization and Imaging

- Generic raster abstractions and axis-aligned raster geometry with bounds- and pixel-density-based construction.
- Deterministic Perlin-noise generation and Gaussian blur for floating-point rasters.
- Mutable `Raster<T>` and `SpatialRaster<T>` data, plus numeric and Boolean raster types with cell-wise operators and geometry-preserving spatial variants.
- Distance, signed-distance, and stroke rasterizers for curves, contours, regions, and collections.
- Direct drawing of curves, contours, filled regions, distance-based colors, arrows, and labeled grids on spatial RGBA rasters.
- 8-bit and 16-bit grayscale and RGBA color types.
- Color helpers for normalized values, blending, temperature heat maps, and darkening/lightening in sRGB, linear RGB, or OKLCH.
- Generic geometry scenes with composable shape and TrueType text layers.
- Text drawing with cached TrueType glyphs or a built-in pixel font supporting Latin and Russian letters.
- 8-bit BMP and 8-/16-bit PNG export helpers with configurable PNG compression.
- PNG and BMP loading from files and streams into mutable rasters.

### Spatial Sampling and Partitioning

- Poisson disk point sampling with constant or spatially varying minimal distance.
- Uniform random sampling of a fixed number of independent points in a rectangle.
- Weighted Voronoi partitioning for positioned items and bounded regions, with cell centroids and Lloyd relaxation.

### Fields

- Deterministic Perlin noise sampling at individual world-space points with `PerlinNoiseField`.
- Influence fields for sampling Boolean, integer, and floating-point values from point or curve sources.
- Source culling and interpolation strategies for local field behavior.
- Heat map rasterization for floating-point influence fields.

## Documentation

Documentation is available at:

[https://akeldov.github.io/Akeldov.Math/Spatial2D/](https://akeldov.github.io/Akeldov.Math/Spatial2D/)
