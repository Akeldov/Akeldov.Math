# Область достижимости по ценам входа и выхода

Шаг из гекса `a` в соседний по стороне гекс `b` стоит `ExitCosts[a] + EntryCosts[b]`. Метод `GetReachableArea` возвращает `BoolHexMap`, в которой отмечены старт и все гексы, достижимые по пути суммарной стоимостью не больше `budget`. Цена входа в стартовый гекс не списывается.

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

В ряду из четырёх гексов первый шаг стоит `2 + 1 = 3`, второй — `0 + 3 = 3`. До гекса 2 можно дойти ровно за 6 очков. Для гекса 3 нужно ещё 3 очка, поэтому в маске отмечены только гексы 0, 1 и 2.

Бесконечная цена входа запрещает войти в гекс. При бесконечной цене выхода в гексе можно закончить путь. Бюджет `float.PositiveInfinity` охватывает все гексы, достижимые по пути с конечной стоимостью.

См. также [GetReachableAreaByEntryCost](reachable-area-by-entry-cost.md) и [GetReachableAreaByExitCost](reachable-area-by-exit-cost.md).
