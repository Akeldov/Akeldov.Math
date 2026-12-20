# Reachability with entry and exit costs

A step from hex `a` to an edge-adjacent hex `b` costs `ExitCosts[a] + EntryCosts[b]`. `GetReachableArea` returns a `BoolHexMap` marking the start and every hex whose cheapest route costs at most `budget`. The start incurs no entry cost.

```csharp
using Akeldov.Math.Hexes;
using Akeldov.Math.Hexes.Pathfinding;
using Akeldov.Math.Spatial2D;

var topology = new HexMapTopology(4, 1, Layout.OddR);
var start = new VectorXYInt(0, 0);
var exitCosts = new HexMap<float>(topology, new[] { 2f, 0f, 2f, 1f });
var entryCosts = new HexMap<float>(topology, new[] { 9f, 1f, 3f, 1f });
var costs = new HexTransferCostMap(exitCosts, entryCosts);

BoolHexMap area = costs.GetReachableArea(start, budget: 6);
```

On this four-hex row, the first step costs `2 + 1 = 3` and the second costs `0 + 3 = 3`. Hex 2 is reachable at exactly 6 points. Reaching hex 3 would cost another 3, so the mask includes only hexes 0, 1 and 2.

An infinite entry cost blocks arrival. A hex with an infinite exit cost can be the endpoint of a route. A budget of `float.PositiveInfinity` includes every hex reachable by a finite-cost route.

See also [GetReachableAreaByEntryCost](reachable-area-by-entry-cost.md) and [GetReachableAreaByExitCost](reachable-area-by-exit-cost.md).
