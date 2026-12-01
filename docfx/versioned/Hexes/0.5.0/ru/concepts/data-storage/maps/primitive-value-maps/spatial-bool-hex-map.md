# SpatialBoolHexMap

Пространственная булева маска нужна, когда важно положение выбранных ячеек в мировых координатах. Её свойство `Geometry` хранит раскладку, начало координат и радиус гекса.

```csharp
using Akeldov.Math.Hexes;
using Akeldov.Math.Hexes.Geometry;

var topology = new HexMapTopology(3, 1, Layout.OddR);
var geometry = new HexMapGeometry(topology, radius: 2f);
var obstacles = new SpatialBoolHexMap(geometry);
obstacles[1] = true;
SpatialBoolHexMap clearance = obstacles.Dilate();
```

В `clearance` отмечены препятствие и его соседи в пределах сетки. Новая маска сохраняет геометрию исходной карты, поэтому её можно наложить на карту препятствий.

Вариант без пространственной геометрии — [BoolHexMap](bool-hex-map.md).

API — <xref:Akeldov.Math.Hexes.SpatialBoolHexMap>.
