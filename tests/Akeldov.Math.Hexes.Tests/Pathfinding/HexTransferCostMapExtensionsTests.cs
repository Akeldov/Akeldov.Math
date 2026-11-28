using Akeldov.Math.Hexes.Pathfinding;
using Akeldov.Math.Spatial2D;

namespace Akeldov.Math.Hexes.Tests.Pathfinding;

public class HexTransferCostMapExtensionsTests
{
    [Test]
    public void SingleMapReachableArea_ChargesTheSelectedEndOfEachStep()
    {
        var topology = new HexMapTopology(5, 1, Layout.OddR);
        IHexMap<float> costs = new HexMap<float>(topology, new[] { 5f, 1f, 0f, float.PositiveInfinity, 1f });

        BoolHexMap byEntry = costs.GetReachableAreaByEntryCost(VectorXYInt.Zero, budget: 1);
        BoolHexMap byExit = costs.GetReachableAreaByExitCost(VectorXYInt.Zero, budget: 1);
        BoolHexMap byExitAtSix = costs.GetReachableAreaByExitCost(VectorXYInt.Zero, budget: 6);

        var indexes = Enumerable.Range(0, topology.Count);
        Assert.That(indexes.Select(i => byEntry[i]), Is.EqualTo(new[] { true, true, true, false, false }));
        Assert.That(indexes.Select(i => byExit[i]), Is.EqualTo(new[] { true, false, false, false, false }));
        Assert.That(indexes.Select(i => byExitAtSix[i]), Is.EqualTo(new[] { true, true, true, true, false }));
    }

    [Test]
    public void SingleMapReachableArea_InfiniteStartCostOnlyBlocksDepartureInExitMode()
    {
        var topology = new HexMapTopology(2, 1, Layout.EvenQ);
        var costs = new HexMap<float>(topology, new[] { float.PositiveInfinity, 0f });

        BoolHexMap byEntry = costs.GetReachableAreaByEntryCost(VectorXYInt.Zero, budget: 0);
        BoolHexMap byExit = costs.GetReachableAreaByExitCost(VectorXYInt.Zero, float.PositiveInfinity);

        Assert.That(byEntry[0] && byEntry[1], Is.True);
        Assert.That(byExit[0], Is.True);
        Assert.That(byExit[1], Is.False);
    }

    [Test]
    public void SingleMapReachableArea_RejectsMissingMapAndInvalidCellCosts()
    {
        IHexMap<float> missing = null!;
        Assert.That(Assert.Throws<ArgumentNullException>(() =>
            missing.GetReachableAreaByEntryCost(VectorXYInt.Zero, 0f))!.ParamName, Is.EqualTo("entryCosts"));
        Assert.That(Assert.Throws<ArgumentNullException>(() =>
            missing.GetReachableAreaByExitCost(VectorXYInt.Zero, 0f))!.ParamName, Is.EqualTo("exitCosts"));

        var topology = new HexMapTopology(2, 1, Layout.EvenR);
        var costs = new HexMap<float>(topology, new[] { 1f, -1f });
        Assert.Throws<InvalidOperationException>(() => costs.GetReachableAreaByEntryCost(VectorXYInt.Zero, 0f));
        Assert.Throws<InvalidOperationException>(() => costs.GetReachableAreaByExitCost(VectorXYInt.Zero, 0f));
    }

    [TestCase(5.5f, false)]
    [TestCase(6f, true)]
    public void GetReachableArea_FindsAffordableDetour(float budget, bool reachesFarHex)
    {
        var topology = new HexMapTopology(3, 2, Layout.OddR);
        var costs = new HexTransferCostMap(
            new HexMap<float>(topology, new[] { 1f, 1f, 1f, 0f, 2f, 1f }),
            new HexMap<float>(topology, new[] { 100f, 100f, 1f, 1f, 1f, float.PositiveInfinity }));

        BoolHexMap area = costs.GetReachableArea(VectorXYInt.Zero, budget);

        Assert.That(area.Topology, Is.EqualTo(topology));
        Assert.That(Enumerable.Range(0, topology.Count).Select(i => area[i]),
            Is.EqualTo(new[] { true, false, reachesFarHex, true, true, false }));
    }

    [TestCase(0f)]
    [TestCase(float.PositiveInfinity)]
    public void GetReachableArea_TraversesFreeStepsAndStopsAtImpassableExit(float budget)
    {
        var topology = new HexMapTopology(4, 1, Layout.EvenQ);
        var costs = new HexTransferCostMap(
            new HexMap<float>(topology, new[] { 0f, 0f, float.PositiveInfinity, 0f }),
            new HexMap<float>(topology, new[] { float.PositiveInfinity, 0f, 0f, 0f }));

        BoolHexMap area = costs.GetReachableArea(VectorXYInt.Zero, budget);

        Assert.That(Enumerable.Range(0, topology.Count).Select(i => area[i]),
            Is.EqualTo(new[] { true, true, true, false }));
    }

    [TestCase(float.NaN)]
    [TestCase(-1f)]
    [TestCase(float.NegativeInfinity)]
    public void GetReachableArea_RejectsInvalidBudget(float budget)
    {
        var map = new HexMap<float>(new HexMapTopology(1, 1, Layout.OddQ));
        var costs = new HexTransferCostMap(map, map);

        Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
            costs.GetReachableArea(VectorXYInt.Zero, budget))!.ParamName, Is.EqualTo("budget"));
    }

    [Test]
    public void GetReachableArea_ValidatesStartAndCostsAcrossTheMap()
    {
        var topology = new HexMapTopology(2, 1, Layout.EvenR);
        var costs = new HexTransferCostMap(new HexMap<float>(topology),
            new HexMap<float>(topology, new[] { 0f, float.NaN }));

        Assert.That(Assert.Throws<ArgumentNullException>(() =>
            HexTransferCostMapExtensions.GetReachableArea(null!, VectorXYInt.Zero, 0f))!.ParamName, Is.EqualTo("costs"));
        Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
            costs.GetReachableArea(new VectorXYInt(2, 0), 0f))!.ParamName, Is.EqualTo("start"));
        Assert.Throws<InvalidOperationException>(() => costs.GetReachableArea(VectorXYInt.Zero, 0f));
    }

    [Test]
    public void FindShortestPath_BetweenNonAdjacentHexes_ReturnsPathAndTotalCost()
    {
        var topology = new HexMapTopology(3, 1, Layout.OddR);
        var exitCosts = new HexMap<float>(topology, new[] { 1f, 2f, 100f });
        var entryCosts = new HexMap<float>(topology, new[] { 100f, 3f, 4f });
        var costs = new HexTransferCostMap(exitCosts, entryCosts);

        HexPath? result = costs.FindShortestPath(new VectorXYInt(0, 0), new VectorXYInt(2, 0));

        Assert.That(result, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(result!.HexIndexes, Is.EqualTo(new[]
            {
                new VectorXYInt(0, 0),
                new VectorXYInt(1, 0),
                new VectorXYInt(2, 0)
            }));
            Assert.That(result.TotalCost, Is.EqualTo(10f));
        });
    }

    [Test]
    public void FindShortestPath_ChoosesLowerCostPathInsteadOfFewerSteps()
    {
        var topology = new HexMapTopology(3, 2, Layout.OddR);
        var exitCosts = new HexMap<float>(topology, new[]
        {
            1f, 100f, 1f,
            1f, 1f, 1f
        });
        var entryCosts = new HexMap<float>(topology, new[]
        {
            1f, 100f, 1f,
            1f, 1f, 1f
        });
        var costs = new HexTransferCostMap(exitCosts, entryCosts);

        HexPath? result = costs.FindShortestPath(new VectorXYInt(0, 0), new VectorXYInt(2, 0));

        Assert.That(result, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(result!.HexIndexes, Is.EqualTo(new[]
            {
                new VectorXYInt(0, 0),
                new VectorXYInt(0, 1),
                new VectorXYInt(1, 1),
                new VectorXYInt(2, 0)
            }));
            Assert.That(result.TotalCost, Is.EqualTo(6f));
        });
    }

    [Test]
    public void FindShortestPath_WhenSourceEqualsDestination_ReturnsZeroCostSingleHexPath()
    {
        var topology = new HexMapTopology(1, 1, Layout.EvenQ);
        var costs = new HexTransferCostMap(
            new HexMap<float>(topology, new[] { 2f }),
            new HexMap<float>(topology, new[] { 3f }));

        HexPath? result = costs.FindShortestPath(VectorXYInt.Zero, VectorXYInt.Zero);

        Assert.That(result, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(result!.HexIndexes, Is.EqualTo(new[] { VectorXYInt.Zero }));
            Assert.That(result.TotalCost, Is.Zero);
        });
    }

    [Test]
    public void FindShortestPath_WhenRouteIsImpassable_ReturnsNull()
    {
        var topology = new HexMapTopology(1, 3, Layout.OddR);
        var costs = new HexTransferCostMap(
            new HexMap<float>(topology, new[] { 1f, 1f, 1f }),
            new HexMap<float>(topology, new[] { 1f, float.PositiveInfinity, 1f }));

        HexPath? result = costs.FindShortestPath(new VectorXYInt(0, 0), new VectorXYInt(0, 2));

        Assert.That(result, Is.Null);
    }

    [Test]
    public void FindShortestPath_WhenArgumentsAreInvalid_Throws()
    {
        var topology = new HexMapTopology(2, 2, Layout.OddQ);
        var costs = new HexTransferCostMap(
            new HexMap<float>(topology),
            new HexMap<float>(topology));

        Assert.Multiple(() =>
        {
            Assert.That(
                Assert.Throws<ArgumentNullException>(() =>
                    HexTransferCostMapExtensions.FindShortestPath(null!, VectorXYInt.Zero, VectorXYInt.Zero))!.ParamName,
                Is.EqualTo("costs"));
            Assert.That(
                Assert.Throws<ArgumentOutOfRangeException>(() =>
                    costs.FindShortestPath(new VectorXYInt(-1, 0), VectorXYInt.Zero))!.ParamName,
                Is.EqualTo("from"));
            Assert.That(
                Assert.Throws<ArgumentOutOfRangeException>(() =>
                    costs.FindShortestPath(VectorXYInt.Zero, new VectorXYInt(2, 0)))!.ParamName,
                Is.EqualTo("to"));
        });
    }

    [TestCase(-1f)]
    [TestCase(float.NaN)]
    [TestCase(float.NegativeInfinity)]
    public void FindShortestPath_WhenCostIsUnsupported_Throws(float invalidCost)
    {
        var topology = new HexMapTopology(2, 1, Layout.OddR);
        var exitCosts = new HexMap<float>(topology, new[] { 1f, invalidCost });
        var entryCosts = new HexMap<float>(topology, new[] { 1f, 1f });
        var costs = new HexTransferCostMap(exitCosts, entryCosts);

        Assert.Throws<InvalidOperationException>(() =>
            costs.FindShortestPath(VectorXYInt.Zero, new VectorXYInt(1, 0)));
    }

    [Test]
    public void HexPath_HexIndexesCannotBeMutatedThroughPublicContract()
    {
        var topology = new HexMapTopology(2, 1, Layout.OddR);
        var costs = new HexTransferCostMap(
            new HexMap<float>(topology),
            new HexMap<float>(topology));
        HexPath result = costs.FindShortestPath(VectorXYInt.Zero, new VectorXYInt(1, 0))!;

        Assert.That(result.HexIndexes, Is.Not.InstanceOf<VectorXYInt[]>());
        Assert.Throws<NotSupportedException>(() =>
            ((IList<VectorXYInt>)result.HexIndexes)[0] = new VectorXYInt(1, 0));
    }
}
