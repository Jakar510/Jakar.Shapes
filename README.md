# Jakar.Shapes

A dependency-light 2D and 3D geometry library for .NET. Every shape is a `struct`, every operation is
`[Pure]`, and the shared behaviour lives on generic interfaces with `static abstract` members so
algorithms can be written once against `IShape<TSelf>` and reused for every model.

**Contributions and ideas are welcome.**

- **Target framework:** `net11.0` (C# 14 — uses the new `extension` member blocks)
- **Dependencies:** [`Jakar.Extensions`](https://www.nuget.org/packages/Jakar.Extensions/), [`ZLinq`](https://www.nuget.org/packages/ZLinq/)
- **License:** MIT

## Installation

```sh
dotnet add package Jakar.Shapes
```

---

## Design

| Idea | What it means in practice |
| --- | --- |
| Value types only | Every model is a `readonly struct` (except `MutableRectangle` / `MutableSize` and their 3D counterparts `MutableBox` / `MutableSize3D`). No allocation for the shapes themselves. |
| `static abstract` factories | Each interface declares `Create(...)`, `Invalid`, `Zero`, `One`, and the arithmetic operators, so generic code can construct and combine shapes without a factory delegate. |
| Extension blocks | Shared geometry (area, perimeter, hit-testing, transforms) is written **once** per interface inside a C# 14 `extension<TShape>( TShape self )` block and applies to every implementer. |
| JSON built in | Shapes are `[JsonModel]` types serialized by Jakar.Json (`IJsonSerializable<TSelf>`): `ToJson()`, `FromJson(...)`, `TryFromJson(...)`, reflection- and allocation-free. Only the constructor data is written; computed members are ignored. |
| Validity over exceptions | `Invalid` is `NaN`-filled rather than null; check `IsValid` / `IsNaN` / `IsFinite` instead of catching. |
| Interop | Implicit conversions to and from `System.Drawing`'s `Point`, `PointF`, `Size`, `SizeF`, `Rectangle`, `RectangleF`, plus scalar promotion (`ReadOnlyPoint p = 5;`). |

### Interface hierarchy

```
IShape<TSelf>  : IValidator, IFormattable, IJsonSerializable<TSelf>, IEqualComparable<TSelf>
  ├── IPoint<TSelf>            + IShapeLocation
  ├── ISize<TSelf>             + IShapeSize
  ├── IThickness<TSelf>
  ├── ILine<TSelf, TPoint>     (+ ILine<TSelf> bound to ReadOnlyPoint)
  ├── ISpline<TSelf, TPoint>   + IStructuralComparable<TSelf>, IValueEnumerable<…>
  ├── IRectangle<TSelf>        + IShapeSize, IShapeLocation
  │     └── IMutableRectangle<TSelf>
  ├── ICircle<TSelf>           + IShapeLocation
  ├── IEllipse<TSelf>          + IShapeLocation
  ├── ITriangle<TSelf>         + IShapeLocation
  ├── IQuadrilateral<TSelf>    + IShapeLocation
  └── IRegularPolygon<TSelf>   + IShapeLocation
```

`IShapeLocation` supplies `Location`, `X`, `Y`; `IShapeSize` supplies `Size`, `Width`, `Height`.

The 3D shapes sit under a parallel root, `IShape3D<TSelf>`, which has the same sentinels and scalar
operators but takes `(xOffset, yOffset, zOffset)` tuples in place of the 2D pairs:

```
IShape3D<TSelf>  : IValidator, IFormattable, IJsonSerializable<TSelf>, IEqualComparable<TSelf>
  ├── IPoint3D<TSelf>            + IShapeLocation3D
  ├── ISize3D<TSelf>             + IShapeSize3D
  ├── IThickness3D<TSelf>
  ├── ILine3D<TSelf>
  ├── ISpline3D<TSelf>           + IStructuralComparable<TSelf>, IValueEnumerable<…>
  ├── IBox<TSelf>                + IShapeSize3D, IShapeLocation3D
  ├── ISphere<TSelf>             + IShapeLocation3D
  ├── IEllipsoid<TSelf>          + IShapeLocation3D
  ├── ITetrahedron<TSelf>        + IShapeLocation3D
  ├── IHexahedron<TSelf>         + IShapeLocation3D
  ├── IRegularPolyhedron<TSelf>  + IShapeLocation3D
  └── IRegularPrism<TSelf>       + IShapeLocation3D
```

`IShapeLocation3D` adds `Z`; `IShapeSize3D` adds `Depth`.

---

## Models

### Primitives

| Type | Shape | Notes |
| --- | --- | --- |
| `ReadOnlyPoint` | `readonly struct (double x, double y)` | Canonical point. Cached constants `Zero`…`Ten` and `NegativeOne`…`NegativeTen`. Converts to/from `Point`, `PointF`, `ReadOnlyPointF`. |
| `ReadOnlyPointF` | `readonly struct (float x, float y)` | Single-precision counterpart. |
| `ReadOnlySize` | `readonly struct (double width, double height)` | Converts to/from `Size`, `SizeF`, `ReadOnlySizeF`. |
| `ReadOnlySizeF` | `readonly struct (float width, float height)` | Single-precision counterpart. |
| `MutableSize` | `struct (double width, double height)` | Settable `Width` / `Height` for layout code. |
| `ReadOnlyThickness` | `readonly struct (left, top, right, bottom)` | Margins/padding. Exposes `HorizontalThickness`, `VerticalThickness`, and `Deconstruct` to 4 or 2 values. |
| `Degrees` | `readonly record struct (double Value)` | Auto-normalised to `[0, 360)`. Implicit to/from `Radians` and `double`. `Angles` caches 0–359. |
| `Radians` | `readonly record struct (double Value)` | Auto-normalised to `[0, 2π)`. Implicit to/from `Degrees` and `double`. `NearlyEquals(other, tolerance)`. |

### Rectangles

| Type | Notes |
| --- | --- |
| `ReadOnlyRectangle` | Immutable `double` rectangle (`X`, `Y`, `Width`, `Height`). |
| `ReadOnlyRectangleF` | Immutable `float` rectangle. |
| `MutableRectangle` | Settable `X`/`Y`/`Width`/`Height`, plus `AddMargin(in ReadOnlyThickness)`, `Round()`, `Floor()`, `Reverse()`. Implements the full `IMutableRectangle<TSelf>` operator set (arithmetic against rectangles, sizes, points, and thicknesses). |

### Lines and curves

| Type | Notes |
| --- | --- |
| `ReadOnlyLine` | `Start` / `End` segment with an `IsFinite` flag (a `false` value models an infinite line through the two points). `Length`, `Slope`, `Center`. |
| `CalculatedLine` | A line defined by a `Func<double, double>` rather than endpoints. Built via `Create`, `CreateNoIntercept`, `CreateWithIntercept`, `CreateWithLog`; sample with `Get(x)` or materialise with `ToSpline(...)`. |
| `Spline` | `params ReadOnlyPoint[]` polyline. Indexable by `int`, `Index`, and `Range`; enumerable through ZLinq; `Round()`, `Floor()`, structural comparison. |
| `Polygon` | Same storage and API as `Spline`, but semantically closed. Produced by `Circle.ToPolygon(...)` and `IRegularPolygon.ToPolygon()`. |

### Curved shapes

| Type | Notes |
| --- | --- |
| `Circle` | `Center` + `Radius`. Implicitly constructible from a point or a scalar radius. |
| `Ellipse` | Axis-aligned `Center` + `RadiusX` + `RadiusY`. A circle is the `RadiusX == RadiusY` case. |

### Triangles and quadrilaterals

| Type | Vertices | Notes |
| --- | --- | --- |
| `Triangle` | `A`, `B`, `C` | Edges `Ab`/`Bc`/`Ca`, angles `Abc`/`Bac`/`Cab`, inscribed and circumscribed circles. |
| `Square`, `Rhombus`, `Trapezoid`, `Kite`, `Parallelogram` | `A`, `B`, `C`, `D` | All implement `IQuadrilateral<TSelf>`. |

> The quadrilateral specialisations are distinguished **by name, not by invariant** — nothing stops a
> `Square` holding four arbitrary points. When the classification has to hold, call the matching
> predicate: `IsSquare`, `IsRhombus`, `IsRectangle`, `IsTrapezoid`, `IsKite`, `IsParallelogram`, `IsConvex`.

### Regular polygons

Each is a `readonly struct (ReadOnlyPoint center, double circumradius, Radians rotation)` implementing
`IRegularPolygon<TSelf>`, with `SideCount` fixed per type so you can overload on the shape:

| Type | `SIDES` | | Type | `SIDES` |
| --- | --- | --- | --- | --- |
| `Pentagon` | 5 | | `Octagon` | 8 |
| `Hexagon` | 6 | | `Nonagon` | 9 |
| `Heptagon` | 7 | | `Decagon` | 10 |

`Rotation` is applied about the centre; zero places the first vertex along `+X`.

### Fitting

| Type | Notes |
| --- | --- |
| `LineOfBestFit` | Static entry point. `Fit(points, primaryPower = null)` returns a `PolynomialFit`; `Calculate(...)` returns an evaluable `CalculatedLine` directly. Accepts a `ReadOnlySpan<ReadOnlyPoint>` or a `Spline`. With `primaryPower: null` it searches degrees `0, 1, -1, 2, -2, …` so simpler equations win ties, using Householder QR with rank-deficiency and rounding-error guards, and pools scratch buffers for large inputs. |
| `PolynomialFit` | Result of a fit: `Coefficients`, `Length`, `IsValid`, `ToCalculatedLine()`. |

### 3D models

Each 3D model mirrors a 2D one and follows the same conventions: `[JsonModel]` structs, `Invalid` / `Zero` / `One`
sentinels, `IsValid` and friends, and generic extension blocks.

| 3D type | 2D counterpart | Notes |
| --- | --- | --- |
| `ReadOnlyPoint3D`, `ReadOnlyPoint3DF` | `ReadOnlyPoint`, `ReadOnlyPointF` | `X`, `Y`, `Z`. Implicit from `ReadOnlyPoint` (Z = 0), explicit back; converts to and from `System.Numerics.Vector3`. |
| `ReadOnlySize3D`, `ReadOnlySize3DF`, `MutableSize3D` | `ReadOnlySize`, `ReadOnlySizeF`, `MutableSize` | `Width`, `Height`, `Depth`. |
| `ReadOnlyBox`, `ReadOnlyBoxF`, `MutableBox` | `ReadOnlyRectangle`, `ReadOnlyRectangleF`, `MutableRectangle` | Axis-aligned cuboid; (X, Y, Z) is the minimum corner. `FromCorners`, and `Create(points)` for a bounding box. |
| `ReadOnlyThickness3D` | `ReadOnlyThickness` | Adds `Front` and `Back`, and `DepthThickness`. |
| `ReadOnlyLine3D` | `ReadOnlyLine` | `Start` / `End` with `IsFinite`. |
| `Sphere` | `Circle` | `Center` + `Radius`. |
| `Ellipsoid` | `Ellipse` | Axis-aligned, one radius per axis. |
| `Tetrahedron` | `Triangle` | Four vertices `A`…`D`. |
| `Cube`, `Rhombohedron`, `Parallelepiped`, `Frustum` | `Square`, `Rhombus`, `Parallelogram`, `Trapezoid` | Hexahedra: eight vertices `A`…`H`, with ABCD one face and E–H above A–D. Like the quadrilaterals, these are distinguished by name. Use `IsCube`, `IsCuboid`, `IsRhombohedron`, `IsParallelepiped` or `IsFrustum` when the shape has to be checked. `Kite` has no counterpart. |
| `RegularTetrahedron`, `RegularHexahedron`, `Octahedron`, `Dodecahedron`, `Icosahedron` | regular polygons | The five Platonic solids: `(center, circumradius, Rotation3D rotation)`, with `FACES` / `VERTICES` / `EDGES` fixed per type. `RegularHexahedron` is the cube given by centre and circumradius; `Cube` is the one given by its corners. |
| `PentagonalPrism` … `DecagonalPrism` | `Pentagon` … `Decagon` | The 2D polygon extruded along Z: `(center, circumradius, height, Radians rotation)`. `Base` returns the 2D polygon. |
| `Spline3D`, `Polygon3D` | `Spline`, `Polygon` | Open and closed paths through 3D points. |
| `Rotation3D` | `Radians` | Yaw (about Z), pitch (about Y) and roll (about X). `Apply` / `ApplyInverse` rotate a point; `AboutZ(angle)` matches the 2D convention. |

There are no 3D counterparts of `CalculatedLine`, `LineOfBestFit` or `PolynomialFit` yet.

### Enumerations

| Type | Values |
| --- | --- |
| `CircleLineRelation` | `Tangent`, `Secant`, `Disjoint` |
| `SphereLineRelation` | `Tangent`, `Secant`, `Disjoint` |
| `Quadrant` (`[Flags]`) | `None`, `Bottom`, `Top`, `Left`, `Right`, `TopLeft`, `TopRight`, `BottomLeft`, `BottomRight` |
| `Octant` (`[Flags]`) | `Quadrant`'s flags plus `Front` and `Back`, and the eight combinations (`TopLeftFront` … `BottomRightBack`) |

---

## Extension surface

Because the members live on generic `extension` blocks, everything below works on **any** implementer
of the interface — including your own types.

| Class | Applies to | Highlights |
| --- | --- | --- |
| `Points` | `IPoint<T>` | `DistanceTo`, `Dot`, `Magnitude`, `AngleBetween`, `Reverse`, `Round`, `Floor`, `Abs`, arithmetic helpers. |
| `Sizes` | `ISize<T>` | `IsPortrait`, `IsLandscape`, `Reverse`, `Round`, `Floor`, arithmetic helpers. |
| `Lines` | `ILine<T>` | `Slope`, `Center`, `WithStart`, `WithEnd`, `Round`, `Floor`, arithmetic helpers. |
| `Rectangles` | `IRectangle<T>` | `TopLeft`/`TopRight`/`BottomLeft`/`BottomRight`, the four sides as `ReadOnlyLine`, `Center`, `Centroid`, `Area`, `Perimeter`, `DiagonalLength`, `BoundingBox`, `Union`, `SharedArea`, `IntersectsWith`, `DoesLineIntersect`, `Contains`/`ContainsAny`/`ContainsAll`, `IsAtLeast`, `Scale`, `Grow`, `Translate`. |
| `Circles` | `ICircle<T>` | `Area`, `Circumference`, `Perimeter`, `Diameter`, `BoundingBox`, `Contains`, `Intersects`, `Encloses`, `PointAt`, `PerimeterPoints`, `RadiusLine`, `DiameterLine` (and `CalculatedLine` variants), `GetLineRelation`, `IsTangent`/`IsSecant`/`IsDisjoint`, `Intersections`, `ToPolygon`, `Scale`, `Grow`, `Translate`, `MoveTo`, `Rotate`. |
| `Ellipses` | `IEllipse<T>` | `SemiMajorAxis`/`SemiMinorAxis`, `MajorAxis`/`MinorAxis`, `Eccentricity`, `IsCircle`, `Area`, `Perimeter`, `PointAt`, `Contains`, `Intersects`, transforms. |
| `Triangles` | `ITriangle<T>` | `Ab`/`Bc`/`Ca`, `Abc`/`Bac`/`Cab` angles, `Area`, `Perimeter`, `Centroid`, `BoundingBox`, `Contains`, `Intersects`, `InscribedCircle`, `CircumscribedCircle`, transforms. |
| `Quadrilaterals` | `IQuadrilateral<T>` | Edges `Ab`/`Bc`/`Cd`/`Da`, diagonals `Ac`/`Bd`, `Area`, `Perimeter`, `Centroid`, `BoundingBox`, the classification predicates, `Contains`, `Intersects`, transforms. |
| `RegularPolygons` | `IRegularPolygon<T>` | `Vertices`, `Edges`, `VertexCount`, `DiagonalCount`, `SideLength(s)`, `Apothem`, `DiagonalLengths`, `InteriorAngle`, `ExteriorAngle`, `CentralAngle`, `Angles`, `Area`, `Perimeter`, `InscribedCircle`, `CircumscribedCircle`, `ToPolygon`, transforms. |
| `Splines` | `ISpline<T>` | `Center`, plus the shared validity helpers. |
| `Shapes` | arrays | `Create` helpers for shape arrays. |
| `Points3D` | `IPoint3D<T>` | `DistanceTo`, `Dot`, `Cross`, `Magnitude`, `Normalize`, `Lerp`, `AngleBetween`, `GetOctant`, arithmetic helpers. |
| `Sizes3D` | `ISize3D<T>` | `Volume`, `SurfaceArea`, `DiagonalLength`, `IsAtLeast`, arithmetic helpers. |
| `Boxes` | `IBox<T>` | `Min`, `Max`, `Center`, `Corners`, `Volume`, `SurfaceArea`, `Contains`, `Encloses`, `IntersectsWith`, `Union`, `Intersection`, `Pad`, `ToParallelepiped`, `Scale`, `Grow`, `Translate`, `MoveTo`. |
| `Lines3D` | `ILine3D<T>` | `Center`, `Direction`, `PointAt`, `ClosestPoint`, `DistanceTo`, `Reverse`, `WithStart`, `WithEnd`. |
| `Spheres` | `ISphere<T>` | `Volume`, `SurfaceArea`, `BoundingBox`, `PointAt`, `Contains`, `Intersects`, `Encloses`, `GetLineRelation`, `IsTangent`/`IsSecant`/`IsDisjoint`, transforms. |
| `Ellipsoids` | `IEllipsoid<T>` | `Volume`, `SurfaceArea` (Knud Thomsen's approximation, within about 1.06%), `IsSphere`, `PointAt`, `Contains`, transforms. |
| `Tetrahedrons` | `ITetrahedron<T>` | Edges, `EdgeLengths`, `FaceAreas`, `Volume`, `SurfaceArea`, `Centroid`, `Contains`, `CircumscribedSphere`, `InscribedSphere`, `IsRegular`, `Rotate(Rotation3D)`. |
| `Hexahedrons` | `IHexahedron<T>` | `Vertices`, `Edges`, `Volume`, `SurfaceArea`, `Centroid`, `BoundingBox`, the classification predicates, `Contains` (for convex solids), `Rotate(Rotation3D)`. |
| `RegularPolyhedra` | `IRegularPolyhedron<T>` | `Vertices`, `Edges`, `EdgeLength`, `Inradius`, `Midradius`, `FaceArea`, `SurfaceArea`, `Volume`, the inscribed, mid- and circumscribed spheres, `Contains`, `WithRotation`, transforms. |
| `RegularPrisms` | `IRegularPrism<T>` | `EndVertices`, `Vertices`, `Edges`, `SideLength`, `Apothem`, `EndArea`, `LateralArea`, `SurfaceArea`, `Volume`, `Contains`, `Rotate`, transforms. |
| `Splines3D` | `ISpline3D<T>` | `Center`, `PathLength`, `BoundingBox`. |

Every extension block also carries the common validity set: `IsValid`, `IsNaN`, `IsFinite`,
`IsInfinity`, `IsInteger`, `IsNegative`, `IsPositive`, `IsZero`, plus `Abs`, `Round`, `Floor`,
`Deconstruct`, and a `ToString(format)` accepting `"json"`, `","`, `"-"`, or `null`.

---

## Usage

```csharp
using Jakar.Shapes;

// Points, sizes and rectangles interop with System.Drawing and with scalars.
ReadOnlyPoint     a    = new(3, 4);
ReadOnlyPoint     b    = 10;                         // (10, 10)
double            dist = a.DistanceTo(b);
ReadOnlyRectangle rect = ReadOnlyRectangle.Create(0, 0, 100, 50);
bool              hit  = rect.Contains(a);
ReadOnlyLine      top  = rect.TopSide;

// Circles.
Circle circle = Circle.Create(new ReadOnlyPoint(0, 0), 5);
double area   = circle.Area;
Polygon approx = circle.ToPolygon(64);
CircleLineRelation relation = circle.GetLineRelation(top);

// Regular polygons — rotation in radians, angles reported in degrees.
Hexagon hex     = Hexagon.Create(ReadOnlyPoint.Zero, circumradius: 10, rotation: Radians.Zero);
Degrees interior = hex.InteriorAngle;                // 120°
Circle  inner    = hex.InscribedCircle;

// Quadrilaterals classify on demand.
Square square = Square.Create(new(0, 0), new(4, 0), new(4, 4), new(0, 4));
bool   real   = square.IsSquare;

// Curve fitting.
Spline         points = Spline.Create(new ReadOnlyPoint(0, 1), new(1, 3), new(2, 7), new(3, 13));
PolynomialFit  fit    = LineOfBestFit.Fit(points.Span);
CalculatedLine line   = fit.ToCalculatedLine();
ReadOnlyPoint  at5    = line.Get(5);

// JSON round-trip.
string json  = circle.ToJson();
Circle again = Circle.FromJson(json);

// 3D works the same way.
ReadOnlyBox     box    = new(0, 0, 0, 2, 3, 4);
double          volume = box.Volume();                 // 24
Sphere          ball   = new(new ReadOnlyPoint3D(1, 1, 1), 2);
bool            inside = ball.Contains(box.Center());
Icosahedron     ico    = Icosahedron.FromEdgeLength(ReadOnlyPoint3D.Zero, 2, new Rotation3D(0.1, 0.2, 0.3));
HexagonalPrism  prism  = new(hex, height: 5);            // the 2D hexagon extruded along Z
```

---

## Repository layout

```
Jakar.Shapes/
  2D/
    Dynamic/        CalculatedLine, LineOfBestFit, PolynomialFit
    Interfaces/     IShape and friends, RefSelect delegates
    Geometry/       the concrete 2D models
    Extensions/     the generic 2D extension blocks
  3D/
    Interfaces/     IShape3D and friends
    Geometry/       the concrete 3D models, Rotation3D
    Extensions/     the generic 3D extension blocks
  Enumerations/     CircleLineRelation, Quadrant, SphereLineRelation, Octant
  Geometry/         Degrees, Radians (angles, shared by every dimension)
Jakar.Shapes.Tests/          unit tests
Jakar.Shapes.Experiments/    scratch console project
```

## Versioning

Versions are **`<.NET major>.<package major>.<package minor>`**, the scheme every `Jakar.*` library uses:

| Part | Meaning | Example |
|---|---|---|
| .NET major | The .NET version the package targets. Moving to a new .NET release changes it. | **10**.1.0 targets .NET 10 |
| Package major | Breaking changes: removed or changed public API, or a different wire format. The minor resets. | 10.**2**.0 → 10.**3**.0 |
| Package minor | New features and fixes that don't break existing code. | 10.2.**0** → 10.2.**1** |

A new package starts at `<.NET major>.1.0`. Pre-releases add a suffix: `10.1.0-beta.1`.

## License

MIT — see [LICENSE.txt](./LICENSE.txt).

Contributions are welcome; please open an issue or submit a pull request on GitHub.
