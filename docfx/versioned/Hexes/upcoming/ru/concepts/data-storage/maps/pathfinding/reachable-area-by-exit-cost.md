# Область достижимости по цене выхода

Используйте `GetReachableAreaByExitCost`, когда очки списываются при выходе из гекса. Шаг из `a` в соседний гекс `b` стоит `exitCosts[a]`. Старт входит в область бесплатно, его цена выхода списывается при первом шаге. Метод возвращает `BoolHexMap` всех гексов, достижимых в пределах бюджета.

```csharp
using Akeldov.Math.Hexes;
using Akeldov.Math.Hexes.Pathfinding;
using Akeldov.Math.Spatial2D;

var topology = new HexMapTopology(4, 1, Layout.OddR);
var start = new VectorXYInt(0, 0);
var exitCosts = new HexMap<float>(topology, new[] { 2f, 1f, 4f, 1f });

BoolHexMap area = exitCosts.GetReachableAreaByExitCost(start, budget: 3);
```

Выход из гекса 0 стоит 2 очка, выход из гекса 1 — ещё одно. До гекса 2 можно дойти ровно за 3 очка. Его цена выхода 4 понадобится только для следующего шага. В маске отмечены гексы 0, 1 и 2.

В гексе с ценой выхода `float.PositiveInfinity` можно закончить путь. Если это старт, достижим только он сам даже при бесконечном бюджете. Нулевая цена выхода позволяет сделать следующий шаг, даже если бюджет исчерпан.

См. также [GetReachableArea](reachable-area.md) и [GetReachableAreaByEntryCost](reachable-area-by-entry-cost.md).
