# Reachability by exit cost

Use `GetReachableAreaByExitCost` when leaving a hex consumes movement points. A step from `a` to an adjacent hex `b` costs `exitCosts[a]`. The start is included at zero cost. The first step charges its exit price. The returned `BoolHexMap` marks all hexes reachable within the budget.

```csharp
using Akeldov.Math.Hexes;
using Akeldov.Math.Hexes.Pathfinding;
using Akeldov.Math.Spatial2D;

var topology = new HexMapTopology(4, 1, Layout.OddR);
var start = new VectorXYInt(0, 0);
var exitCosts = new HexMap<float>(topology, new[] { 2f, 1f, 4f, 1f });

BoolHexMap area = exitCosts.GetReachableAreaByExitCost(start, budget: 3);
```

Leaving hex 0 costs 2 points and leaving hex 1 costs another point. Hex 2 is reachable at exactly 3. Its exit cost of 4 applies only if the route continues. The mask includes hexes 0, 1 and 2.

A hex with an exit cost of `float.PositiveInfinity` can be the endpoint of a route. If it is the start, only the start is reachable, even with an infinite budget. A zero exit cost permits another step after the budget has been exhausted.

See also [GetReachableArea](reachable-area.md) and [GetReachableAreaByEntryCost](reachable-area-by-entry-cost.md).
