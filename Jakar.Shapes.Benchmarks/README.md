# Jakar.Shapes benchmarks

Hot-path benchmarks: each one walks 1,024 shapes by `ref readonly`, the way Jakar.Graphs consumes them.

```powershell
dotnet run -c Release -p:JakarUmbrella=false --project Jakar.Shapes.Benchmarks -- --filter '*'
```

BenchmarkDotNet 0.15.8 can't generate a net11.0 project, so the benchmarks use the in-process toolchain (`ShapeBenchmarks.InProcessConfig`).

## 11.3.0 by-ref / allocation pass (2026-12-13)

"Before" is 11.3.0 ahead of this pass; "after" includes it. Same machine, same settings (Throughput, 4 warmup + 12 measured iterations).
Differences under about 10% are run-to-run noise: a head-to-head re-run of the two `ContainsPoint` rows put the two builds within 4% of each other.

| Benchmark (1,024 ops) | Before | After | Speed-up | Alloc before | Alloc after |
|---|--:|--:|--:|--:|--:|
| Point2D_DistanceTo | 2,064 ns | 2,049 ns | 1.01× | - | - |
| Point2D_Add | 709 ns | 705 ns | 1.01× | - | - |
| Rectangle_Union | 3,676 ns | 3,585 ns | 1.03× | - | - |
| Rectangle_IntersectsWith | 1,252 ns | 1,206 ns | 1.04× | - | - |
| Rectangle_ContainsPoint | 1,200 ns | 1,290 ns | 0.93× | - | - |
| Circle_Intersects | 2,231 ns | 2,147 ns | 1.04× | - | - |
| Triangle_Area | 1,143 ns | 1,100 ns | 1.04× | - | - |
| Hexagon_Contains | 10,217 ns | 2,445 ns | 4.18× | - | - |
| Point3D_Cross | 1,106 ns | 1,060 ns | 1.04× | - | - |
| Box_Union | 5,053 ns | 4,915 ns | 1.03× | - | - |
| Box_ContainsPoint | 1,502 ns | 1,665 ns | 0.90× | - | - |
| Sphere_Intersects | 2,186 ns | 2,160 ns | 1.01× | - | - |
| Tetrahedron_Volume | 3,290 ns | 3,274 ns | 1.00× | - | - |
| Cube_Volume | 65,747 ns | 31,225 ns | 2.11× | 614400 B | - |
| Cube_Volume_Generic | 71,670 ns | 34,966 ns | 2.05× | 614401 B | - |
| Cube_SurfaceArea | 67,127 ns | 25,101 ns | 2.67× | 614400 B | - |
| Cube_Contains | 142,004 ns | 41,578 ns | 3.42× | 1228801 B | - |
| Cube_IsCube | 91,407 ns | 89,634 ns | 1.02× | - | - |
| Cube_Rotate | 205,475 ns | 25,455 ns | 8.07× | - | - |
| Cube_AddOffset | 724 ns | 720 ns | 1.01× | - | - |
| Frustum_IsFrustum | 56,138 ns | 55,887 ns | 1.00× | - | - |
| Dodecahedron_Volume | 2,366 ns | 2,366 ns | 1.00× | - | - |
| Dodecahedron_Contains | 7,017 ns | 6,502 ns | 1.08× | - | - |
| Prism_Contains | 11,289 ns | 2,779 ns | 4.06× | - | - |
| Spline3D_PathLength | 2,139 ns | 2,140 ns | 1.00× | - | - |
### What changed

- **`Hexahedrons`: no allocation.** `Volume`, `SurfaceArea` and `Contains` built a six-element face array on every call. The faces are now unrolled at each use.
- **`RotationMatrix3D`.** `Rotation3D.ToMatrix()` does the three `SinCos` calls once. `Rotate` (hexahedra, tetrahedra) and the polyhedron `Vertices` reuse the matrix instead of recomputing it per point.
- **Regular polygon / prism `Contains`.** These were ray casts over freshly computed vertices (2D) and one `SinCos` per side (prisms). Now the point is rotated into the shape's local frame once and tested against a cached table of side normals (`SideNormals`).
- **`[MethodImpl(AggressiveInlining)]`** on the point math helpers (`Dot`, `Cross`, `Magnitude`, `DistanceTo`, `DistanceSquaredTo`, `Lerp`) and on the hexahedron face helpers. Without it the JIT left `Cross` and `Triple` as calls inside the volume and containment loops.
- **`in` parameters.** Concrete shape types larger than 16 bytes (`ReadOnlyPoint3D`, `Rotation3D`, boxes, lines, circles, polygons, polyhedra, …) are now passed `in`. The scalar and tuple operators take `in TSelf self`.
- **Concrete `in`-receiver extensions.** These are for `Cube`, `Rhombohedron`, `Parallelepiped` and `Frustum`, because a generic extension receiver can't be `in`.

### Deliberately not done

- **Generic `in T` parameters.** Every member read through a generic `in T` copies the whole value (verified). By-value is cheaper.
- **`in` on structs of 16 bytes or less** (`ReadOnlyPoint`, `ReadOnlySize`, `Radians`, `…F` types). These travel in registers already.
- **`in` on `Mutable*` types.** They aren't readonly, so `in` would make defensive copies.
- **`[UnscopedRef] ref readonly` property returns.** The shape properties are 24-byte points read into locals. Returning refs would change every interface and the JSON contract for no measurable gain.
