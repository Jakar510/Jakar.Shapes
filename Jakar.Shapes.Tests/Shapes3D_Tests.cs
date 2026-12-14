// Jakar.Extensions :: Jakar.Shapes.Tests
// 12/13/2026

using Jakar.Shapes.Interfaces;



namespace Jakar.Shapes.Tests;


[TestFixture]
public sealed class Shapes3D_Tests : Assert
{
    private const  double TOLERANCE = 1e-9;
    private static readonly double SQRT2 = Math.Sqrt(2);
    private static readonly double SQRT3 = Math.Sqrt(3);
    private static readonly double SQRT5 = Math.Sqrt(5);
    private static readonly Rotation3D Turned = new(new Radians(0.3), new Radians(1.1), new Radians(-0.7));


    private static void            AreClose( double expected, double actual, double tolerance = TOLERANCE ) => Assert.That(actual, Is.EqualTo(expected).Within(Math.Abs(expected) * tolerance + tolerance));
    private static void            AreClose( ReadOnlyPoint3D expected, ReadOnlyPoint3D actual ) => Assert.That(actual.DistanceTo(expected), Is.LessThan(1e-9), $"expected {expected}, got {actual}");
    private static ReadOnlyPoint3D P( double x, double y, double z ) => new(x, y, z);

    /// <summary> A 2 x 2 square at Z = 0 under a 1 x 1 square at Z = 1, both centred on (1, 1). </summary>
    internal static Frustum SquareFrustum() => new(P(0, 0, 0), P(2, 0, 0), P(2, 2, 0), P(0, 2, 0), P(0.5, 0.5, 1), P(1.5, 0.5, 1), P(1.5, 1.5, 1), P(0.5, 1.5, 1));


    // ---------------------------------------------------------------------------------------------------------
    // points and rotations
    // ---------------------------------------------------------------------------------------------------------

    [Test] public void Point_VectorMath()
    {
        ReadOnlyPoint3D x = P(1, 0, 0), y = P(0, 1, 0);
        AreClose(P(0, 0, 1), x.Cross(y));
        AreClose(0, x.Dot(y));
        AreClose(13, P(3, 4, 12).Magnitude());
        AreClose(1,  P(3, 4, 12).Normalize().Magnitude());
        AreClose(Math.PI / 2, P(0, 0, 0).AngleBetween(x, y));
        AreClose(P(-1, -2, -3), -P(1, 2, 3));
        AreClose(P(2, 3, 4), P(1, 2, 3) + 1);
        AreClose(P(2, 4, 6), P(1, 2, 3) * ( 2, 2, 2 ));
        AreClose(P(0.5, 1, 1.5), P(0, 0, 0).Lerp(P(1, 2, 3), 0.5));
    }

    [Test] public void Point_Octant()
    {
        Assert.That(P(1,  1,  1).GetOctant(),  Is.EqualTo(Octant.TopRightFront));
        Assert.That(P(-1, -1, -1).GetOctant(), Is.EqualTo(Octant.BottomLeftBack));
        Assert.That(P(0,  0,  0).GetOctant(),  Is.EqualTo(Octant.None));
    }

    [Test] public void Point_ConvertsTo2DAndBack()
    {
        ReadOnlyPoint3D lifted = new ReadOnlyPoint(3, 4);
        AreClose(P(3, 4, 0), lifted);
        Assert.That((ReadOnlyPoint)P(3, 4, 9), Is.EqualTo(new ReadOnlyPoint(3, 4)));
    }

    [Test] public void Rotation_AboutZ_MatchesTheTwoDimensionalConvention()
    {
        AreClose(P(0, 1, 0), Rotation3D.AboutZ(new Radians(Math.PI / 2)).Apply(P(1, 0, 0)));
    }

    [Test] public void Rotation_InverseUndoesApply()
    {
        ReadOnlyPoint3D point = P(1.5, -2, 0.25);
        AreClose(point, Turned.ApplyInverse(Turned.Apply(point)));
        AreClose(point.Magnitude(), Turned.Apply(point).Magnitude());
    }


    // ---------------------------------------------------------------------------------------------------------
    // boxes, sizes, thickness
    // ---------------------------------------------------------------------------------------------------------

    [Test] public void Box_Measurements()
    {
        ReadOnlyBox box = new(1, 2, 3, 2, 3, 4);
        AreClose(24, box.Volume());
        AreClose(52, box.SurfaceArea());
        AreClose(Math.Sqrt(29), box.DiagonalLength());
        AreClose(P(2, 3.5, 5), box.Center());
        AreClose(P(3, 5,   7), box.Max());
    }

    [Test] public void Box_ContainsAndIntersects()
    {
        ReadOnlyBox box = new(0, 0, 0, 2, 2, 2);
        Assert.That(box.Contains(P(1, 1, 1)), Is.True);
        Assert.That(box.Contains(P(2, 2, 2)), Is.True);
        Assert.That(box.Contains(P(1, 1, 3)), Is.False);
        Assert.That(box.Encloses(new ReadOnlyBox(0.5, 0.5, 0.5, 1, 1, 1)), Is.True);

        ReadOnlyBox other = new(1, 1, 1, 2, 2, 2);
        Assert.That(box.IntersectsWith(other), Is.True);
        Assert.That(box.Intersection(other), Is.EqualTo(new ReadOnlyBox(1, 1, 1, 1, 1, 1)));
        Assert.That(box.Union(other),        Is.EqualTo(new ReadOnlyBox(0, 0, 0, 3, 3, 3)));
        Assert.That(box.IntersectsWith(new ReadOnlyBox(5, 5, 5, 1, 1, 1)), Is.False);
    }

    [Test] public void Box_FromPointsAndCorners()
    {
        Assert.That(ReadOnlyBox.Create<ReadOnlyPoint3D>(P(1, 5, -1), P(3, 2, 4), P(2, 3, 0)), Is.EqualTo(new ReadOnlyBox(1, 2, -1, 2, 3, 5)));
        Assert.That(ReadOnlyBox.FromCorners(P(3, 2, 4), P(1, 5, -1)),                         Is.EqualTo(new ReadOnlyBox(1, 2, -1, 2, 3, 5)));
    }

    [Test] public void Box_AsParallelepiped_IsACuboidWithTheSameVolume()
    {
        Parallelepiped solid = new ReadOnlyBox(1, 2, 3, 2, 3, 4).ToParallelepiped();
        Assert.That(solid.IsCuboid(), Is.True);
        Assert.That(solid.IsCube(),   Is.False);
        AreClose(24, solid.Volume());
        AreClose(52, solid.SurfaceArea());
    }

    [Test] public void Box_PadAndArithmetic()
    {
        ReadOnlyBox box = new(0, 0, 0, 10, 10, 10);
        Assert.That(box.Pad(new ReadOnlyThickness3D(1)), Is.EqualTo(new ReadOnlyBox(1, 1, 1, 8, 8, 8)));
        Assert.That(box + 2,                             Is.EqualTo(new ReadOnlyBox(0, 0, 0, 12, 12, 12)));
        Assert.That(box + ( 1, 2, 3 ),                   Is.EqualTo(new ReadOnlyBox(0, 0, 0, 11, 12, 13)));
    }

    [Test] public void MutableBox_SetsInPlace()
    {
        MutableBox box = new(0, 0, 0, 1, 1, 1) { Location = P(1, 2, 3), Depth = 5 };
        Assert.That((ReadOnlyBox)box, Is.EqualTo(new ReadOnlyBox(1, 2, 3, 1, 1, 5)));
    }

    [Test] public void Size_Measurements()
    {
        ReadOnlySize3D size = new(2, 3, 4);
        AreClose(24, size.Volume());
        AreClose(52, size.SurfaceArea());
        Assert.That(size.IsAtLeast(new ReadOnlySize3D(1, 3, 4)), Is.True);
        Assert.That(size.IsAtLeast(new ReadOnlySize3D(1, 3, 5)), Is.False);
    }

    [Test] public void Thickness_Totals()
    {
        ReadOnlyThickness3D thickness = new(1, 2, 3, 4, 5, 6);
        AreClose(4,  thickness.HorizontalThickness);
        AreClose(6,  thickness.VerticalThickness);
        AreClose(11, thickness.DepthThickness);
    }


    // ---------------------------------------------------------------------------------------------------------
    // lines, spheres, ellipsoids
    // ---------------------------------------------------------------------------------------------------------

    [Test] public void Line_ClosestPointRespectsIsFinite()
    {
        ReadOnlyLine3D segment = new(P(0, 0, 0), P(1, 0, 0));
        ReadOnlyLine3D infinite = new(P(0, 0, 0), P(1, 0, 0), false);
        AreClose(13, new ReadOnlyLine3D(P(0, 0, 0), P(3, 4, 12)).Length);
        AreClose(P(1, 0, 0), segment.ClosestPoint(P(5, 1, 0)));
        AreClose(P(5, 0, 0), infinite.ClosestPoint(P(5, 1, 0)));
        AreClose(1, infinite.DistanceTo(P(5, 1, 0)));
        AreClose(P(0.5, 0, 0), segment.Center());
    }

    [Test] public void Sphere_Measurements()
    {
        Sphere sphere = new(P(1, 2, 3), 2);
        AreClose(32.0 / 3.0 * Math.PI, sphere.Volume());
        AreClose(16 * Math.PI, sphere.SurfaceArea());
        Assert.That(sphere.BoundingBox(), Is.EqualTo(new ReadOnlyBox(-1, 0, 1, 4, 4, 4)));
        Assert.That(sphere.Contains(P(1, 2, 5)),   Is.True);
        Assert.That(sphere.Contains(P(1, 2, 5.1)), Is.False);
        AreClose(P(1, 2, 5), sphere.PointAt(Radians.Zero, Radians.Zero));
    }

    [Test] public void Sphere_LineRelations()
    {
        Sphere sphere = new(P(0, 0, 0), 1);
        Assert.That(sphere.GetLineRelation(new ReadOnlyLine3D(P(-2, 0, 0), P(2, 0, 0))), Is.EqualTo(SphereLineRelation.Secant));
        Assert.That(sphere.GetLineRelation(new ReadOnlyLine3D(P(-2, 1, 0), P(2, 1, 0))), Is.EqualTo(SphereLineRelation.Tangent));
        Assert.That(sphere.GetLineRelation(new ReadOnlyLine3D(P(-2, 0, 3), P(2, 0, 3))), Is.EqualTo(SphereLineRelation.Disjoint));
    }

    [Test] public void Sphere_IntersectsAndEncloses()
    {
        Sphere big = new(P(0, 0, 0), 5);
        Assert.That(big.Intersects(new Sphere(P(6, 0, 0), 1.5)), Is.True);
        Assert.That(big.Intersects(new Sphere(P(9, 0, 0), 1)),   Is.False);
        Assert.That(big.Encloses(new Sphere(P(1, 1, 1), 1)),     Is.True);
        Assert.That(big.Intersects(new ReadOnlyBox(4, 0, 0, 1, 1, 1)), Is.True);
    }

    [Test] public void Sphere_Operators()
    {
        Sphere sphere = new(P(1, 1, 1), 2);
        Assert.That(sphere + 1,           Is.EqualTo(new Sphere(P(1, 1, 1), 3)));
        Assert.That(sphere * 2,           Is.EqualTo(new Sphere(P(1, 1, 1), 4)));
        Assert.That(sphere + ( 1, 2, 3 ), Is.EqualTo(new Sphere(P(2, 3, 4), 2)));
    }

    [Test] public void Ellipsoid_Measurements()
    {
        Ellipsoid ellipsoid = new(P(0, 0, 0), 3, 2, 1);
        AreClose(8 * Math.PI, ellipsoid.Volume());
        Assert.That(ellipsoid.Contains(P(3, 0, 0)), Is.True);
        Assert.That(ellipsoid.Contains(P(0, 2.1, 0)), Is.False);
        Assert.That(ellipsoid.IsSphere(), Is.False);

        // Thomsen's approximation is exact for a sphere.
        Ellipsoid round = new Sphere(P(0, 0, 0), 2);
        Assert.That(round.IsSphere(), Is.True);
        AreClose(16 * Math.PI, round.SurfaceArea());
    }


    // ---------------------------------------------------------------------------------------------------------
    // tetrahedra and hexahedra
    // ---------------------------------------------------------------------------------------------------------

    [Test] public void Tetrahedron_Measurements()
    {
        Tetrahedron corner = new(P(0, 0, 0), P(1, 0, 0), P(0, 1, 0), P(0, 0, 1));
        AreClose(1.0 / 6.0, corner.Volume());
        AreClose(1.5 + SQRT3 / 2, corner.SurfaceArea());
        AreClose(P(0.25, 0.25, 0.25), corner.Centroid());
        Assert.That(corner.Contains(P(0.1, 0.1, 0.1)), Is.True);
        Assert.That(corner.Contains(P(0.5, 0.5, 0.5)), Is.False);

        Sphere outer = corner.CircumscribedSphere();
        AreClose(P(0.5, 0.5, 0.5), outer.Center);
        AreClose(SQRT3 / 2, outer.Radius);

        Sphere inner = corner.InscribedSphere();
        AreClose(0.5 / ( 1.5 + SQRT3 / 2 ), inner.Radius);
        AreClose(P(inner.Radius, inner.Radius, inner.Radius), inner.Center);
    }

    [Test] public void Tetrahedron_RotationKeepsVolume()
    {
        Tetrahedron corner = new(P(0, 0, 0), P(1, 0, 0), P(0, 1, 0), P(0, 0, 1));
        AreClose(corner.Volume(), corner.Rotate(Turned).Volume());
        AreClose(corner.Centroid(), corner.Rotate(Turned).Centroid());
        Assert.That(corner.IsRegular(), Is.False);
    }

    [Test] public void Cube_Measurements()
    {
        Cube cube = Cube.FromEdge(P(1, 1, 1), 2);
        Assert.That(cube.IsCube(), Is.True);
        AreClose(8,  cube.Volume());
        AreClose(24, cube.SurfaceArea());
        AreClose(P(2, 2, 2), cube.Centroid());
        Assert.That(cube.Contains(P(2, 2, 2)),   Is.True);
        Assert.That(cube.Contains(P(3, 3, 3)),   Is.True);
        Assert.That(cube.Contains(P(3.1, 2, 2)), Is.False);
        Assert.That(cube.BoundingBox(), Is.EqualTo(new ReadOnlyBox(1, 1, 1, 2, 2, 2)));

        Cube turned = cube.Rotate(Turned);
        Assert.That(turned.IsCube(), Is.True);
        AreClose(8, turned.Volume());
    }

    [Test] public void Parallelepiped_Measurements()
    {
        ReadOnlyPoint3D u = P(2, 0, 0), v = P(1, 1, 0), w = P(0, 1, 3);
        Parallelepiped solid = Parallelepiped.FromVectors(P(0, 0, 0), u, v, w);
        Assert.That(solid.IsParallelepiped(), Is.True);
        Assert.That(solid.IsCuboid(),         Is.False);
        Assert.That(solid.IsRhombohedron(),   Is.False);
        AreClose(Math.Abs(u.Dot(v.Cross(w))), solid.Volume());
        Assert.That(solid.Contains(solid.Centroid()), Is.True);
        Assert.That(solid.Contains(P(-1, 0, 0)),      Is.False);
    }

    [Test] public void Rhombohedron_IsRecognised()
    {
        Rhombohedron solid = Rhombohedron.FromVectors(P(0, 0, 0), P(1, 0, 0), P(0.6, 0.8, 0), P(0.6, 0, 0.8));
        Assert.That(solid.IsRhombohedron(), Is.True);
        Assert.That(solid.IsCube(),         Is.False);
        AreClose(0.64, solid.Volume());
    }

    [Test] public void Frustum_Measurements()
    {
        Frustum frustum = SquareFrustum();
        Assert.That(frustum.IsFrustum(),        Is.True);
        Assert.That(frustum.IsParallelepiped(), Is.False);

        // V = h / 3 * (A1 + A2 + sqrt(A1 * A2))
        AreClose(7.0 / 3.0, frustum.Volume());
        Assert.That(frustum.Contains(P(1, 1, 0.5)),   Is.True);
        Assert.That(frustum.Contains(P(0.1, 0.1, 0.9)), Is.False);
        Assert.That(Cube.FromEdge(P(0, 0, 0), 1).IsFrustum(), Is.True, "a prism counts, as a parallelogram counts as a trapezoid");
    }

    [Test] public void Hexahedron_EdgesAndVertices()
    {
        Cube                         cube     = Cube.FromEdge(P(0, 0, 0), 1);
        ReadOnlySpan<ReadOnlyLine3D> edges    = cube.Edges(stackalloc ReadOnlyLine3D[Hexahedrons.EDGES]);
        ReadOnlySpan<ReadOnlyPoint3D> vertices = cube.Vertices(stackalloc ReadOnlyPoint3D[Hexahedrons.VERTICES]);
        Assert.That(vertices.Length, Is.EqualTo(8));
        foreach ( ReadOnlyLine3D edge in edges ) { AreClose(1, edge.Length); }
    }


    // ---------------------------------------------------------------------------------------------------------
    // regular polyhedra
    // ---------------------------------------------------------------------------------------------------------

    private static void CheckPolyhedron<TPolyhedron>( int vertices, int edges, int faces, double volumePerEdgeCubed, double areaPerEdgeSquared )
        where TPolyhedron : struct, IRegularPolyhedron<TPolyhedron>
    {
        Assert.That(TPolyhedron.VertexCount, Is.EqualTo(vertices));
        Assert.That(TPolyhedron.EdgeCount,   Is.EqualTo(edges));
        Assert.That(TPolyhedron.FaceCount,   Is.EqualTo(faces));
        Assert.That(vertices - edges + faces, Is.EqualTo(2), "Euler's formula");

        const double    a      = 1.5;
        ReadOnlyPoint3D center = P(1, -2, 3);
        TPolyhedron     plain  = TPolyhedron.Create(center, a / RegularPolyhedra.UnitEdgeLength<TPolyhedron>());

        AreClose(a,                          plain.EdgeLength());
        AreClose(volumePerEdgeCubed * a * a * a, plain.Volume());
        AreClose(areaPerEdgeSquared * a * a, plain.SurfaceArea());

        Span<ReadOnlyPoint3D> vertexBuffer = stackalloc ReadOnlyPoint3D[RegularPolyhedra.MAX_VERTICES];
        Span<ReadOnlyLine3D>  edgeBuffer   = stackalloc ReadOnlyLine3D[RegularPolyhedra.MAX_EDGES];

        foreach ( TPolyhedron solid in (ReadOnlySpan<TPolyhedron>)[plain, TPolyhedron.Create(center, plain.Circumradius, Turned)] )
        {
            ReadOnlySpan<ReadOnlyPoint3D> corners = solid.Vertices(vertexBuffer);
            Assert.That(corners.Length, Is.EqualTo(vertices));

            foreach ( ReadOnlyPoint3D corner in corners )
            {
                AreClose(solid.Circumradius, corner.DistanceTo(center));
                Assert.That(solid.Contains(corner),                                           Is.True,  "a vertex is on the solid");
                Assert.That(solid.Contains(center + ( corner - center ) * 1.01),              Is.False, "just past a vertex is outside");
            }

            ReadOnlySpan<ReadOnlyLine3D> lines = solid.Edges(edgeBuffer);
            Assert.That(lines.Length, Is.EqualTo(edges));
            foreach ( ReadOnlyLine3D line in lines ) { AreClose(a, line.Length); }

            Assert.That(solid.Contains(center), Is.True);
            Assert.That(solid.Contains(center + P(0, 0, solid.Inradius() * 0.99)), Is.True, "inside the inscribed sphere");
        }
    }

    [Test] public void RegularTetrahedron_Matches() => CheckPolyhedron<RegularTetrahedron>(4,  6,  4,  1 / ( 6 * SQRT2 ),             SQRT3);
    [Test] public void RegularHexahedron_Matches()  => CheckPolyhedron<RegularHexahedron>(8,  12, 6,  1,                             6);
    [Test] public void Octahedron_Matches()         => CheckPolyhedron<Octahedron>(6,         12, 8,  SQRT2 / 3,                     2 * SQRT3);
    [Test] public void Dodecahedron_Matches()       => CheckPolyhedron<Dodecahedron>(20,      30, 12, ( 15 + 7 * SQRT5 ) / 4,        3 * Math.Sqrt(25 + 10 * SQRT5));
    [Test] public void Icosahedron_Matches()        => CheckPolyhedron<Icosahedron>(12,       30, 20, 5 * ( 3 + SQRT5 ) / 12,        5 * SQRT3);

    [Test] public void RegularPolyhedron_FromEdgeLength()
    {
        Icosahedron solid = Icosahedron.FromEdgeLength(P(0, 0, 0), 2);
        AreClose(2, solid.EdgeLength());
        AreClose(solid.Circumradius, solid.CircumscribedSphere().Radius);
        Assert.That(solid.Inradius(), Is.LessThan(solid.Midradius()));
        Assert.That(solid.Midradius(), Is.LessThan(solid.Circumradius));
    }


    // ---------------------------------------------------------------------------------------------------------
    // prisms
    // ---------------------------------------------------------------------------------------------------------

    [Test] public void Prism_MatchesItsTwoDimensionalBase()
    {
        HexagonalPrism prism = new(P(1, 2, 3), 2, 5, new Radians(0.4));
        Hexagon        end   = prism.Base;
        AreClose(end.Area() * 5,      prism.Volume());
        AreClose(end.Perimeter() * 5, prism.LateralArea());
        AreClose(2 * end.Area() + end.Perimeter() * 5, prism.SurfaceArea());
        Assert.That(new HexagonalPrism(end, 5, 3), Is.EqualTo(prism));
    }

    [Test] public void Prism_VerticesEdgesAndContains()
    {
        OctagonalPrism prism = new(P(0, 0, 0), 2, 4, new Radians(0.2));
        ReadOnlySpan<ReadOnlyPoint3D> vertices = prism.Vertices(stackalloc ReadOnlyPoint3D[2 * RegularPrisms.MAX_SIDES]);
        Assert.That(vertices.Length,      Is.EqualTo(16));
        Assert.That(prism.FaceCount,      Is.EqualTo(10));

        ReadOnlySpan<ReadOnlyLine3D> edges = prism.Edges(stackalloc ReadOnlyLine3D[3 * RegularPrisms.MAX_SIDES]);
        Assert.That(edges.Length, Is.EqualTo(24));
        AreClose(prism.SideLength(), edges[0].Length);
        AreClose(4,                  edges[^1].Length);

        foreach ( ReadOnlyPoint3D vertex in vertices ) { Assert.That(prism.Contains(vertex), Is.True); }

        Assert.That(prism.Contains(P(0, 0, 2.1)),             Is.False);
        Assert.That(prism.Contains(P(prism.Apothem() * 0.99, 0, 0) ), Is.True);
        Assert.That(prism.Contains(P(2.01, 0, 0)),            Is.False);
    }


    // ---------------------------------------------------------------------------------------------------------
    // splines
    // ---------------------------------------------------------------------------------------------------------

    [Test] public void Spline_PathLengthAndBounds()
    {
        Spline3D path = new(P(0, 0, 0), P(3, 4, 0), P(3, 4, 12));
        AreClose(17, path.PathLength());
        Assert.That(path.BoundingBox(), Is.EqualTo(new ReadOnlyBox(0, 0, 0, 3, 4, 12)));
        AreClose(P(2, 8.0 / 3.0, 4), path.Center());

        Polygon3D triangle = new(P(0, 0, 0), P(3, 0, 0), P(3, 4, 0));
        AreClose(12, triangle.PathLength(closed: true));
        Assert.That(( triangle + 1 )[0], Is.EqualTo(P(1, 1, 1)));
    }


    // ---------------------------------------------------------------------------------------------------------
    // concrete in-receiver overloads for the eight-corner hexahedra
    // ---------------------------------------------------------------------------------------------------------

    private static readonly Cube READONLY_CUBE = Cube.FromEdge(new ReadOnlyPoint3D(1, 1, 1), 2);

    private static (double volume, double area, ReadOnlyPoint3D centroid, bool cube, THexahedron scaled) ViaGeneric<THexahedron>( THexahedron self )
        where THexahedron : struct, IHexahedron<THexahedron> => ( self.Volume(), self.SurfaceArea(), self.Centroid(), self.IsCube(), self.Scale(2) );

    [Test] public void Hexahedron_ConcreteOverloads_MatchGeneric()
    {
        Cube                cube = Cube.FromEdge(P(1, 1, 1), 2);
        ref readonly Cube   r    = ref cube;
        (double volume, double area, ReadOnlyPoint3D centroid, bool isCube, Cube scaled) = ViaGeneric(cube);

        AreClose(volume, r.Volume());
        AreClose(volume, READONLY_CUBE.Volume());
        AreClose(volume, Cube.FromEdge(P(1, 1, 1), 2).Volume());
        AreClose(area,   r.SurfaceArea());
        AreClose(centroid, r.Centroid());
        Assert.That(r.IsCube(),   Is.EqualTo(isCube));
        Assert.That(r.Scale(2),   Is.EqualTo(scaled));
        Assert.That(r.Vertices(stackalloc ReadOnlyPoint3D[Hexahedrons.VERTICES]).Length, Is.EqualTo(Hexahedrons.VERTICES));
        Assert.That(cube,         Is.EqualTo(Cube.FromEdge(P(1, 1, 1), 2)), "the in receiver must not mutate the original");

        Parallelepiped box = Parallelepiped.Create(cube.A, cube.B, cube.C, cube.D, cube.E, cube.F, cube.G, cube.H);
        AreClose(ViaGeneric(box).volume, box.Volume());
        Rhombohedron rhombohedron = Rhombohedron.Create(cube.A, cube.B, cube.C, cube.D, cube.E, cube.F, cube.G, cube.H);
        AreClose(ViaGeneric(rhombohedron).volume, rhombohedron.Volume());
        Frustum frustum = Frustum.Create(cube.A, cube.B, cube.C, cube.D, cube.E, cube.F, cube.G, cube.H);
        AreClose(ViaGeneric(frustum).volume, frustum.Volume());
        Assert.That(frustum.IsFrustum(), Is.True);
    }


    // ---------------------------------------------------------------------------------------------------------
    // regular polygon / prism containment: the cached side-normal test must agree with ray casting the vertices
    // ---------------------------------------------------------------------------------------------------------

    private static bool RayCast( ReadOnlySpan<ReadOnlyPoint> polygon, in ReadOnlyPoint point )
    {
        bool inside = false;
        for ( int i = 0, j = polygon.Length - 1; i < polygon.Length; j = i++ )
        {
            ReadOnlyPoint p = polygon[i];
            ReadOnlyPoint q = polygon[j];
            if ( p.Y > point.Y != q.Y > point.Y && point.X < ( q.X - p.X ) * ( point.Y - p.Y ) / ( q.Y - p.Y ) + p.X ) { inside = !inside; }
        }

        return inside;
    }

    private static double SegmentDistance( in ReadOnlyPoint a, in ReadOnlyPoint b, in ReadOnlyPoint p )
    {
        double dx = b.X - a.X, dy = b.Y - a.Y;
        double t  = Math.Clamp(( ( p.X - a.X ) * dx + ( p.Y - a.Y ) * dy ) / ( dx * dx + dy * dy ), 0, 1);
        double ex = a.X + t * dx - p.X, ey = a.Y + t * dy - p.Y;
        return Math.Sqrt(ex * ex + ey * ey);
    }

    private static void CheckPolygonContains<TPolygon>( Random random )
        where TPolygon : struct, IRegularPolygon<TPolygon>
    {
        for ( int n = 0; n < 200; n++ )
        {
            TPolygon            polygon  = TPolygon.Create(new ReadOnlyPoint(random.NextDouble() * 4 - 2, random.NextDouble() * 4 - 2), random.NextDouble() * 3 + 0.5, new Radians(random.NextDouble() * 7 - 3.5));
            ReadOnlySpan<ReadOnlyPoint> vertices = polygon.Vertices(stackalloc ReadOnlyPoint[RegularPolygons.MAX_SIDES]);
            ReadOnlyPoint       point    = new(polygon.Center.X + random.NextDouble() * 8 - 4, polygon.Center.Y + random.NextDouble() * 8 - 4);

            // skip points within a hair of an edge, where ray casting itself is ambiguous
            bool nearEdge = false;
            for ( int i = 0, j = vertices.Length - 1; i < vertices.Length; j = i++ ) { nearEdge |= SegmentDistance(vertices[j], vertices[i], point) < 1e-6; }
            if ( nearEdge ) { continue; }

            Assert.That(polygon.Contains(point), Is.EqualTo(RayCast(vertices, point)), $"{typeof(TPolygon).Name} {polygon} at {point}");
        }
    }

    [Test] public void RegularPolygon_Contains_MatchesRayCasting()
    {
        Random random = new(7);
        CheckPolygonContains<Pentagon>(random);
        CheckPolygonContains<Hexagon>(random);
        CheckPolygonContains<Heptagon>(random);
        CheckPolygonContains<Octagon>(random);
        CheckPolygonContains<Nonagon>(random);
        CheckPolygonContains<Decagon>(random);
    }

    [Test] public void RegularPrism_Contains_MatchesBasePolygon()
    {
        Random random = new(11);
        for ( int n = 0; n < 500; n++ )
        {
            HeptagonalPrism prism = new(P(random.NextDouble(), random.NextDouble(), random.NextDouble()), random.NextDouble() * 3 + 0.5, 2, new Radians(random.NextDouble() * 7 - 3.5));
            ReadOnlyPoint3D point = P(prism.Center.X + random.NextDouble() * 8 - 4, prism.Center.Y + random.NextDouble() * 8 - 4, prism.Center.Z + random.NextDouble() * 1.8 - 0.9);
            Assert.That(prism.Contains(point), Is.EqualTo(prism.Base.Contains(new ReadOnlyPoint(point.X, point.Y))));
        }
    }


    [Test] public void Rotation_MatrixMatchesApply()
    {
        Rotation3D       rotation = new(new Radians(0.7), new Radians(-0.4), new Radians(1.9));
        RotationMatrix3D matrix   = rotation.ToMatrix();
        ReadOnlyPoint3D  point    = P(1.5, -2, 3.25);
        ReadOnlyPoint3D  origin   = P(-1, 4, 0.5);

        AreClose(rotation.Apply(point),         matrix.Apply(point));
        AreClose(rotation.Apply(point, origin), matrix.Apply(point, origin));
        AreClose(point,                         matrix.ApplyInverse(matrix.Apply(point)));
        AreClose(point,                         Rotation3D.Zero.ToMatrix().Apply(point));
    }
}
