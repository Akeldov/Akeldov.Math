# BoolHexMap

Булева маска показывает, какие гексы удовлетворяют условию, например какие ячейки заблокированы. При создании маски все значения равны `false`.

```csharp
using Akeldov.Math.Hexes;

var topology = new HexMapTopology(3, 1, Layout.OddR);
var blocked = new BoolHexMap(topology);
blocked[1] = true;
BoolHexMap allowed = !blocked;
```

В `allowed[1]` получится `false`. Маски с одинаковой топологией можно пересечь (`&`), объединить (`|`) или выбрать ячейки, отмеченные ровно в одной маске (`^`). Каждый оператор создаёт новую маску.

Пространственный вариант — [SpatialBoolHexMap](spatial-bool-hex-map.md).

API — <xref:Akeldov.Math.Hexes.BoolHexMap>.
