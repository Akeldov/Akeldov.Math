# Reachability by entry cost

Use `GetReachableAreaByEntryCost` when entering terrain consumes movement points, for example when stepping into a forest. Moving from `a` to an adjacent hex `b` costs `entryCosts[b]`. The start is already occupied and is included at zero cost. The returned `BoolHexMap` marks the hexes reachable within the budget.

```csharp
using Akeldov.Math.Hexes;
using Akeldov.Math.Hexes.Pathfinding;
using Akeldov.Math.Spatial2D;

var topology = new HexMapTopology(4, 1, Layout.OddR);
var start = new VectorXYInt(0, 0);
var entryCosts = new HexMap<float>(topology, new[] { 2f, 1f, 4f, 1f });

BoolHexMap area = entryCosts.GetReachableAreaByEntryCost(start, budget: 3);
```

Starting at hex 0, entering hex 1 costs one point. Entering hex 2 would bring the total to `1 + 4 = 5`, above the budget of 3. Only hexes 0 and 1 are reachable.

An entry cost of `float.PositiveInfinity` blocks arrival from any neighbor. If the start has this price, the search can still leave it. Even with zero budget, a route can continue through hexes with zero entry costs.

See also [GetReachableArea](reachable-area.md) and [GetReachableAreaByExitCost](reachable-area-by-exit-cost.md).
