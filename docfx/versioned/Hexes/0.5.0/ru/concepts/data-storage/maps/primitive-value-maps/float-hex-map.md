# FloatHexMap

Карта значений `float` подходит для высот, температур и других измерений. Метод `Rescale` переводит минимум и максимум в границы заданного интервала и пропорционально пересчитывает промежуточные значения.

```csharp
using Akeldov.Math.Hexes;

var topology = new HexMapTopology(3, 1, Layout.OddR);
var elevation = new FloatHexMap(topology, new[] { 100f, 150f, 200f });
FloatHexMap normalized = elevation.Rescale(0f, 1f);
```

Новые высоты равны `0f`, `0.5f` и `1f`. Если исходная высота во всех ячейках одинакова, `Rescale` заполняет результат нижней границей заданного интервала.

Пространственный вариант — [SpatialFloatHexMap](spatial-float-hex-map.md).

API — <xref:Akeldov.Math.Hexes.FloatHexMap>.
