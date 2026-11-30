using System.Globalization;
using Akeldov.Math.Hexes;
using Akeldov.Math.Hexes.Geometry;
using Akeldov.Math.Hexes.Partitioning.CellularPotts;
using Akeldov.Math.Hexes.Partitioning.PerlinNoise;
using Akeldov.Math.Hexes.Partitioning.Voronoi;
using Akeldov.Math.Spatial2D;
using Akeldov.Math.Spatial2D.Partitioning.Voronoi;

// Run from the repository root. The project restores the same packages as the versioned wiki.
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
string output = args.Length == 1 ? args[0] : "docfx/assets/hexes/partitioning";
Directory.CreateDirectory(output);

var geometry = new HexMapGeometry(7, 5, VectorXY.Zero, 1, Layout.OddR);
var centers = new HexCenterMap(geometry);
var a = new PointXY(1.7f, 3);
var b = new PointXY(9.3f, 3);
var sites = new[] { new Site(a, 1), new Site(b, 1) };
var equal = centers.PartitionByVoronoi(sites);
var weighted = centers.PartitionByVoronoi(new[] { new Site(a, 2), sites[1] });

var discrete = new Figure(404, 246);
var map = discrete.Map(centers, 41, 40, 28, i => Figure.Color(equal[i]));
map.CenterDots();
float bisectorX = (a.X + b.X) / 2;
map.Line(bisectorX, -1, bisectorX, 7, dashed: true);
map.Ring(new VectorXYInt(3, 2));
map.Site(a, "A");
map.Site(b, "B");
discrete.Save(output, "center-assignment");

var comparison = new Figure(620, 242);
var probe = new VectorXYInt(3, 1);
var point = centers[probe];
double distanceA = SquaredDistance(point, a);
double distanceB = SquaredDistance(point, b);
for (int panel = 0; panel < 2; panel++)
{
    int left = panel * 310;
    int weight = panel + 1;
    var partition = panel == 0 ? equal : weighted;
    comparison.Label(left + 155, 24, $"w(A) = {weight}     ·     w(B) = 1");
    var panelMap = comparison.Map(centers, left + 38, 59, 20, i => Figure.Color(partition[i]));
    panelMap.Ring(probe);
    panelMap.Site(a, "A");
    panelMap.Site(b, "B");
    comparison.Label(left + 155, 225, $"A ≈ {distanceA:0.0}/{weight * weight} ≈ {distanceA / (weight * weight):0.0}   ·   B ≈ {distanceB:0.0}");
}
comparison.Save(output, "weighted-sites");

var regionalSites = new[] { new Site(centers[new VectorXYInt(0, 2)], 1), new Site(centers[new VectorXYInt(4, 2)], 1) };
var regions = new HexMap<int?>(geometry.Topology);
for (int y = 0; y < 5; y++)
for (int x = 0; x < 7; x++)
    regions[new VectorXYInt(x, y)] = (x, y) is (1, 0) or (1, 1) or (5, 4) ? null : x < 4 ? 10 : 20;

var regional = centers.PartitionByVoronoi(regions, regionalSites);
var regionFigure = new Figure(404, 277);
var regionMap = regionFigure.Map(centers, 41, 65, 28, i => Figure.Color(regional[i]));
regionFigure.Label(105, 23, "ID = 10");
regionFigure.Label(302, 23, "ID = 20");
regionMap.RegionBoundary(regions);
regionMap.Ring(new VectorXYInt(3, 2));
regionMap.Site(regionalSites[0].Position, "A");
regionMap.Site(regionalSites[1].Position, "B");
regionFigure.Save(output, "regional-mask");

var participation = new BoolHexMap(geometry.Topology);
for (int y = 0; y < 5; y++)
for (int x = 0; x < 7; x++)
    participation[new VectorXYInt(x, y)] = x != 2;
var islandSites = new[] { new Site(centers[new VectorXYInt(1, 2)], 2.2f), new Site(centers[new VectorXYInt(5, 2)], 1) };
var original = centers.PartitionByVoronoi(participation, islandSites);
var reassigned = centers.PartitionByVoronoi(participation, islandSites,
    new VoronoiHexPartitionParameters(exclavePolicy: ExclavePolicy.ReassignToClosestCell));
var exclaves = new Figure(620, 211);
for (int panel = 0; panel < 2; panel++)
{
    int left = panel * 310;
    var partition = panel == 0 ? original : reassigned;
    exclaves.Label(left + 155, 24, panel == 0 ? "LeaveAsIs" : "ReassignToClosestCell");
    var panelMap = exclaves.Map(centers, left + 38, 60, 20, i => Figure.Color(partition[i]));
    foreach (var index in panelMap.Indices())
        if (original[index] != reassigned[index])
            panelMap.Outline(index);
    panelMap.Site(islandSites[0].Position, "A");
    panelMap.Site(islandSites[1].Position, "B");
}
exclaves.Save(output, "exclave-reassignment");

const int seed = 42;
var landscape = new HexMapGeometry(14, 9, VectorXY.Zero, 1, Layout.OddR);
var terrainCenters = new HexCenterMap(landscape);
var parameters = new PerlinNoisePartitionParameters(scale: 8);
var noise = landscape.CreatePerlinNoise(seed, parameters.Scale, parameters.Octaves,
    parameters.Persistence, parameters.Lacunarity, parameters.Offset);
var targets = new[] { new PerlinNoisePartitionTarget(7, 30), new(42, 50), new(99, 20) };
var bands = landscape.PartitionByPerlinNoise(targets, parameters, seed);
var diffused = bands.DiffuseByCellularPotts(new CellularPottsParameters(
    stepCount: 12, temperature: 0.5f, boundaryEnergy: 1, areaPenalty: 0.5f,
    connectivity: CellularPottsConnectivity.None), new Random(seed));

var evolution = new Figure(708, 199);
evolution.Label(118, 24, "Perlin");
var samples = Enumerable.Range(0, landscape.Topology.Count).Select(i => noise[i]).ToArray();
float min = samples.Min(), max = samples.Max();
evolution.Map(terrainCenters, 16, 50, 8.5, i =>
{
    int shade = 30 + (int)Math.Round((noise[i] - min) / (max - min) * 196);
    return $"#{shade:X2}{shade:X2}{shade:X2}";
});
evolution.Label(118, 180, $"{min:0.00} → {max:0.00}   ·   seed = {seed}");
for (int panel = 1; panel <= 2; panel++)
{
    int left = 236 * panel;
    var partition = panel == 1 ? bands : diffused;
    evolution.Label(left + 118, 24, panel == 1 ? "PartitionByPerlinNoise" : "DiffuseByCellularPotts");
    evolution.Map(terrainCenters, left + 16, 50, 8.5, i => Figure.Color(partition[i]));
    for (int n = 0; n < partition.Cells.Count; n++)
    {
        var cell = partition.Cells[n];
        evolution.Count(left + 36 + n * 72, 175, cell.Id, cell.HexIndexes.Count);
    }
}
evolution.Save(output, "noise-and-diffusion");

static double SquaredDistance(PointXY a, PointXY b) =>
    (a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y);
