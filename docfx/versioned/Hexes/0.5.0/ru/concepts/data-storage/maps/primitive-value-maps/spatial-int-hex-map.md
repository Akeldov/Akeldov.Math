# SpatialIntHexMap

Пространственная целочисленная карта хранит счётчики или стоимости на сетке с заданным положением в мире. Поэлементные арифметические операции и сравнения сохраняют это положение.

```csharp
using Akeldov.Math.Hexes;
using Akeldov.Math.Hexes.Geometry;

var topology = new HexMapTopology(3, 1, Layout.OddR);
var geometry = new HexMapGeometry(topology, radius: 2f);
var cost = new SpatialIntHexMap(geometry, new[] { 1, 3, 5 });
SpatialIntHexMap roundTrip = cost * 2;
SpatialBoolHexMap withinBudget = roundTrip <= 6;
```

В бюджет укладываются первые два гекса. Обе результирующие карты сохраняют `cost.Geometry`, поэтому маску можно отобразить поверх исходной карты стоимости.

Вариант без пространственной геометрии — [IntHexMap](int-hex-map.md).

API — <xref:Akeldov.Math.Hexes.SpatialIntHexMap>.
