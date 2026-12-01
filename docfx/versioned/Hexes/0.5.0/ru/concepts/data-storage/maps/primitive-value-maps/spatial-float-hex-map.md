# SpatialFloatHexMap

Пространственная карта значений `float` подходит для поля измерений, привязанного к мировым координатам. Каждый гекс хранит одно число. Сравнение с порогом выбирает ячейки и сохраняет их положение.

```csharp
using Akeldov.Math.Hexes;
using Akeldov.Math.Hexes.Geometry;

var topology = new HexMapTopology(3, 1, Layout.OddR);
var geometry = new HexMapGeometry(topology, radius: 2f);
var elevation = new SpatialFloatHexMap(geometry, new[] { 1.5f, 2f, 4.5f });
SpatialBoolHexMap flooded = elevation <= 2f;
```

Первые два гекса находятся на уровне воды или ниже. Чтобы передать поле в код, принимающий `SpatialHexMap<float>`, используйте неявное преобразование. Оба представления используют одну геометрию и общий массив значений.

Вариант без пространственной геометрии — [FloatHexMap](float-hex-map.md).

API — <xref:Akeldov.Math.Hexes.SpatialFloatHexMap>.
