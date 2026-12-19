using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Akeldov.Math.Spatial2D;

namespace Akeldov.Math.Hexes
{
    /// <summary>
    /// Describes the dimensions and layout of a rectangular hex map.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public readonly struct HexMapTopology : IEquatable<HexMapTopology>
    {
        /// <summary>
        /// Initializes a new hex map topology.
        /// </summary>
        /// <param name="resolution">The map resolution in hexes.</param>
        /// <param name="layout">The hex layout used by the map.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when a <paramref name="resolution"/> component is negative, or
        /// when <paramref name="layout"/> is not supported.
        /// </exception>
        /// <exception cref="OverflowException">Thrown when the cell count does not fit <see cref="int"/>.</exception>
        public HexMapTopology(VectorXYInt resolution, Layout layout)
        {
            if (resolution.X < 0 || resolution.Y < 0)
                throw new ArgumentOutOfRangeException(nameof(resolution), resolution, "Map resolution components must be non-negative.");

            switch (layout)
            {
                case Layout.OddR:
                case Layout.EvenR:
                case Layout.OddQ:
                case Layout.EvenQ:
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(layout));
            }

            _ = checked(resolution.X * resolution.Y);

            Resolution = resolution;
            Layout = layout;
        }

        /// <summary>
        /// Initializes a new hex map topology.
        /// </summary>
        /// <param name="width">The map width in hexes.</param>
        /// <param name="height">The map height in hexes.</param>
        /// <param name="layout">The hex layout used by the map.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when <paramref name="width"/> or <paramref name="height"/> is negative, or
        /// when <paramref name="layout"/> is not supported.
        /// </exception>
        /// <exception cref="OverflowException">Thrown when the cell count does not fit <see cref="int"/>.</exception>
        public HexMapTopology(int width, int height, Layout layout)
        {
            if (width < 0)
                throw new ArgumentOutOfRangeException(nameof(width));

            if (height < 0)
                throw new ArgumentOutOfRangeException(nameof(height));

            switch (layout)
            {
                case Layout.OddR:
                case Layout.EvenR:
                case Layout.OddQ:
                case Layout.EvenQ:
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(layout));
            }

            _ = checked(width * height);

            Resolution = new VectorXYInt(width, height);
            Layout = layout;
        }

        /// <summary>
        /// Gets the map resolution in hexes.
        /// </summary>
        public VectorXYInt Resolution { get; }

        /// <summary>
        /// Gets the total number of cells in the map.
        /// </summary>
        public int Count => checked(Resolution.X * Resolution.Y);

        /// <summary>
        /// Gets the hex layout used by the map.
        /// </summary>
        public Layout Layout { get; }

        /// <summary>
        /// Checks whether the specified offset-grid coordinates are within the map.
        /// </summary>
        /// <param name="index">The zero-based X/Y coordinates of the hex cell.</param>
        /// <returns><see langword="true"/> if both coordinates are within the map bounds.</returns>
        public bool Contains(VectorXYInt index) => Contains(index.X, index.Y);

        /// <summary>
        /// Checks whether the specified flat index is within the map.
        /// </summary>
        /// <param name="index">The zero-based row-major index of the hex cell.</param>
        /// <returns><see langword="true"/> if <c>0 &lt;= index &lt; Count</c>.</returns>
        public bool Contains(int index) => (uint)index < (uint)Count;

        /// <summary>
        /// Checks whether the specified offset-grid coordinates are within the map.
        /// </summary>
        /// <param name="x">The zero-based column of the hex cell.</param>
        /// <param name="y">The zero-based row of the hex cell.</param>
        /// <returns>
        /// <see langword="true"/> if <c>0 &lt;= x &lt; Resolution.X</c> and <c>0 &lt;= y &lt; Resolution.Y</c>.
        /// </returns>
        public bool Contains(int x, int y) =>
            (uint)x < (uint)Resolution.X && (uint)y < (uint)Resolution.Y;

        /// <summary>
        /// Indicates whether this topology has the same dimensions and layout as another topology.
        /// </summary>
        /// <param name="other">The topology to compare with this topology.</param>
        /// <returns><see langword="true"/> if both topologies are equal; otherwise, <see langword="false"/>.</returns>
        public bool Equals(HexMapTopology other)
        {
            return Resolution == other.Resolution && Layout == other.Layout;
        }

        /// <inheritdoc/>
        public override bool Equals(object? obj)
        {
            return obj is HexMapTopology other && Equals(other);
        }

        /// <inheritdoc/>
        public override int GetHashCode()
        {
            return HashCode.Combine(Resolution, Layout);
        }

        /// <inheritdoc/>
        public override string ToString()
        {
            return string.Format(
                CultureInfo.InvariantCulture,
                "HexMapTopology(width: {0}, height: {1}, layout: {2})",
                Resolution.X,
                Resolution.Y,
                Layout);
        }

        /// <summary>
        /// Deconstructs this topology into its width, height, and layout.
        /// </summary>
        /// <param name="width">The map width in hexes.</param>
        /// <param name="height">The map height in hexes.</param>
        /// <param name="layout">The hex layout used by the map.</param>
        public void Deconstruct(out int width, out int height, out Layout layout)
        {
            width = Resolution.X;
            height = Resolution.Y;
            layout = Layout;
        }

        /// <summary>
        /// Indicates whether two topologies are equal.
        /// </summary>
        /// <param name="left">The first topology.</param>
        /// <param name="right">The second topology.</param>
        /// <returns><see langword="true"/> if both topologies are equal; otherwise, <see langword="false"/>.</returns>
        public static bool operator ==(HexMapTopology left, HexMapTopology right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Indicates whether two topologies are different.
        /// </summary>
        /// <param name="left">The first topology.</param>
        /// <param name="right">The second topology.</param>
        /// <returns><see langword="true"/> if the topologies differ; otherwise, <see langword="false"/>.</returns>
        public static bool operator !=(HexMapTopology left, HexMapTopology right)
        {
            return !left.Equals(right);
        }
    }
}
