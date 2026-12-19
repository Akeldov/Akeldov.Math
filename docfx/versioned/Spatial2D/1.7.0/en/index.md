# Akeldov.Math.Spatial2D

Spatial2D provides two-dimensional geometry, curves, contours, regions, rasterization,
spatial sampling, partitioning, and scalar fields.

## Install

```powershell
dotnet add package Akeldov.Math.Spatial2D --version 1.7.0
```

The package targets .NET Standard 2.1 and .NET 6.

## New in 1.7.0

Use [PerlinNoiseField](concepts/fields/noise/perlin-noise-field.md) to sample noise at
individual world coordinates without allocating a raster. For example, you can query terrain
height along a path or pass the field to an algorithm that accepts `IFloatField`.

Each sample is between 0 and 1. With the same seed and settings, the field reproduces the
same value at a given point regardless of the order in which you query points.

[View the package on NuGet](https://www.nuget.org/packages/Akeldov.Math.Spatial2D/)
