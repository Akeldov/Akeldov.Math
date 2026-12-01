# Карты примитивных значений

Выбирайте карту по типу значения в ячейке. Пространственный вариант нужен, когда важны начало координат и радиус гекса, например при наложении поля высот на местность.

| Значение в ячейке | Только топология | С геометрией |
|---|---|---|
| `bool` | [BoolHexMap](primitive-value-maps/bool-hex-map.md) | [SpatialBoolHexMap](primitive-value-maps/spatial-bool-hex-map.md) |
| `int` | [IntHexMap](primitive-value-maps/int-hex-map.md) | [SpatialIntHexMap](primitive-value-maps/spatial-int-hex-map.md) |
| `float` | [FloatHexMap](primitive-value-maps/float-hex-map.md) | [SpatialFloatHexMap](primitive-value-maps/spatial-float-hex-map.md) |

Конструктор с массивом использует его как хранилище карты. Передайте по одному значению на ячейку в порядке обхода по строкам. Если карте нужна собственная копия, предварительно скопируйте массив.

[Примеры поэлементных операций](../../../how-to-guides/maps-and-topology/use-specialized-hex-maps.md).
