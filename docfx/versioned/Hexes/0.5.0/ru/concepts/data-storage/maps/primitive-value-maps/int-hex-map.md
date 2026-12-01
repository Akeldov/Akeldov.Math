# IntHexMap

Целочисленная карта подходит для счётчиков, стоимости перемещения и меток местности. Сравнение с порогом даёт булеву маску с результатом для каждого гекса.

```csharp
using Akeldov.Math.Hexes;

var topology = new HexMapTopology(3, 1, Layout.OddR);
var cost = new IntHexMap(topology, new[] { 2, 5, 3 });
BoolHexMap affordable = cost <= 3;
```

Маска содержит `true`, `false`, `true` по порядку ячеек в строке. Метод `ToValueMask` выбирает ячейки по набору меток, а `GetMinMax` находит минимальную и максимальную стоимость за один проход.

Пространственный вариант — [SpatialIntHexMap](spatial-int-hex-map.md).

API — <xref:Akeldov.Math.Hexes.IntHexMap>.
