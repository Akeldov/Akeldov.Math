# Область достижимости по цене входа

Используйте `GetReachableAreaByEntryCost`, когда очки списываются при входе на местность, например в лес. Шаг из `a` в соседний гекс `b` стоит `entryCosts[b]`. Стартовый гекс уже занят и входит в область бесплатно. Результат — `BoolHexMap` гексов, до которых можно дойти в пределах бюджета.

```csharp
using Akeldov.Math.Hexes;
using Akeldov.Math.Hexes.Pathfinding;
using Akeldov.Math.Spatial2D;

var topology = new HexMapTopology(4, 1, Layout.OddR);
var start = new VectorXYInt(0, 0);
var entryCosts = new HexMap<float>(topology, new[] { 2f, 1f, 4f, 1f });

BoolHexMap area = entryCosts.GetReachableAreaByEntryCost(start, budget: 3);
```

При старте из гекса 0 вход в гекс 1 стоит одно очко. Чтобы войти в гекс 2, понадобится суммарно `1 + 4 = 5` очков при бюджете 3. Достижимы только гексы 0 и 1.

Цена входа `float.PositiveInfinity` закрывает вход из любого соседа. Если такая цена задана у старта, из него можно выйти. При нулевом бюджете можно продолжать путь через гексы с нулевой ценой входа.

См. также [GetReachableArea](reachable-area.md) и [GetReachableAreaByExitCost](reachable-area-by-exit-cost.md).
