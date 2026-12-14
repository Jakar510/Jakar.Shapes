// Jakar.Extensions :: Jakar.Shapes.Tests
// 12/13/2026

using Jakar.Json;



namespace Jakar.Shapes.Tests;


[TestFixture]
public sealed class Json3D_Tests : Assert
{
    private static readonly Rotation3D R = new(new Radians(0.25), new Radians(0.5), new Radians(0.75));
    private static ReadOnlyPoint3D P( double x, double y, double z ) => new(x, y, z);

    private static void RoundTrip<TShape>( TShape value )
        where TShape : IJsonSerializable<TShape>, IEquatable<TShape>
    {
        string json = JsonCodec.ToJson(value);
        TestContext.Out.WriteLine($"{typeof(TShape).Name}: {json}");

        TShape back = JsonCodec.FromJson<TShape>(json);
        Assert.That(back.Equals(value),       Is.True, json);
        Assert.That(JsonCodec.ToJson(back), Is.EqualTo(json));
    }


    [Test] public void ReadOnlyPoint3D_RoundTrips()     => RoundTrip(P(1.5, -2.25, 3));
    [Test] public void ReadOnlyPoint3DF_RoundTrips()    => RoundTrip(new ReadOnlyPoint3DF(1.5f, -2.25f, 3f));
    [Test] public void ReadOnlySize3D_RoundTrips()      => RoundTrip(new ReadOnlySize3D(3, 4.5, 6));
    [Test] public void ReadOnlySize3DF_RoundTrips()     => RoundTrip(new ReadOnlySize3DF(3f, 4.5f, 6f));
    [Test] public void MutableSize3D_RoundTrips()       => RoundTrip(new MutableSize3D(3, 4.5, 6));
    [Test] public void ReadOnlyBox_RoundTrips()         => RoundTrip(new ReadOnlyBox(1, 2, 3, 4, 5, 6));
    [Test] public void ReadOnlyBoxF_RoundTrips()        => RoundTrip(new ReadOnlyBoxF(1f, 2f, 3f, 4f, 5f, 6f));
    [Test] public void MutableBox_RoundTrips()          => RoundTrip(new MutableBox(1, 2, 3, 4, 5, 6));
    [Test] public void ReadOnlyThickness3D_RoundTrips() => RoundTrip(new ReadOnlyThickness3D(1, 2, 3, 4, 5, 6));
    [Test] public void ReadOnlyLine3D_RoundTrips()      => RoundTrip(new ReadOnlyLine3D(P(0, 0, 0), P(3, 4, 12), false));
    [Test] public void Rotation3D_RoundTrips()          => RoundTrip(R);
    [Test] public void Sphere_RoundTrips()              => RoundTrip(new Sphere(P(1, 2, 3), 5));
    [Test] public void Ellipsoid_RoundTrips()           => RoundTrip(new Ellipsoid(P(1, 2, 3), 5, 3, 2));
    [Test] public void Tetrahedron_RoundTrips()         => RoundTrip(new Tetrahedron(P(0, 0, 0), P(1, 0, 0), P(0, 1, 0), P(0, 0, 1)));
    [Test] public void Cube_RoundTrips()                => RoundTrip(Cube.FromEdge(P(1, 2, 3), 2));
    [Test] public void Rhombohedron_RoundTrips()        => RoundTrip(Rhombohedron.FromVectors(P(0, 0, 0), P(1, 0, 0), P(0.6, 0.8, 0), P(0.6, 0, 0.8)));
    [Test] public void Parallelepiped_RoundTrips()      => RoundTrip(Parallelepiped.FromVectors(P(0, 0, 0), P(2, 0, 0), P(1, 1, 0), P(0, 1, 3)));
    [Test] public void Frustum_RoundTrips()             => RoundTrip(Shapes3D_Tests.SquareFrustum());
    [Test] public void RegularTetrahedron_RoundTrips()  => RoundTrip(new RegularTetrahedron(P(1, 2, 3), 2, R));
    [Test] public void RegularHexahedron_RoundTrips()   => RoundTrip(new RegularHexahedron(P(1, 2, 3), 2, R));
    [Test] public void Octahedron_RoundTrips()          => RoundTrip(new Octahedron(P(1, 2, 3), 2, R));
    [Test] public void Dodecahedron_RoundTrips()        => RoundTrip(new Dodecahedron(P(1, 2, 3), 2, R));
    [Test] public void Icosahedron_RoundTrips()         => RoundTrip(new Icosahedron(P(1, 2, 3), 2, R));
    [Test] public void PentagonalPrism_RoundTrips()     => RoundTrip(new PentagonalPrism(P(1, 2, 3), 3, 4, new Radians(0.5)));
    [Test] public void HexagonalPrism_RoundTrips()      => RoundTrip(new HexagonalPrism(P(1, 2, 3), 3, 4, new Radians(0.5)));
    [Test] public void HeptagonalPrism_RoundTrips()     => RoundTrip(new HeptagonalPrism(P(1, 2, 3), 3, 4, new Radians(0.5)));
    [Test] public void OctagonalPrism_RoundTrips()      => RoundTrip(new OctagonalPrism(P(1, 2, 3), 3, 4, new Radians(0.5)));
    [Test] public void NonagonalPrism_RoundTrips()      => RoundTrip(new NonagonalPrism(P(1, 2, 3), 3, 4, new Radians(0.5)));
    [Test] public void DecagonalPrism_RoundTrips()      => RoundTrip(new DecagonalPrism(P(1, 2, 3), 3, 4, new Radians(0.5)));
    [Test] public void Spline3D_RoundTrips()            => RoundTrip(new Spline3D(P(0, 0, 0), P(1, 2, 3), P(3, 1, 2)));
    [Test] public void Polygon3D_RoundTrips()           => RoundTrip(new Polygon3D(P(0, 0, 0), P(4, 0, 0), P(2, 3, 1)));


    // Computed members (Location, Size, Length, the thickness totals, a prism's Base, ...) are ignored: only the constructor data is written.
    [Test] public void ReadOnlyBox_WritesOnlyItsBounds() => Assert.That(JsonCodec.ToJson(new ReadOnlyBox(1, 2, 3, 4, 5, 6)), Is.EqualTo("""{"X" : 1,"Y" : 2,"Z" : 3,"Width" : 4,"Height" : 5,"Depth" : 6}"""));
    [Test] public void MutableBox_WritesOnlyItsBounds()  => Assert.That(JsonCodec.ToJson(new MutableBox(1, 2, 3, 4, 5, 6)),  Is.EqualTo("""{"X" : 1,"Y" : 2,"Z" : 3,"Width" : 4,"Height" : 5,"Depth" : 6}"""));

    [Test] public void ReadOnlyThickness3D_WritesOnlyItsSides() =>
        Assert.That(JsonCodec.ToJson(new ReadOnlyThickness3D(1, 2, 3, 4, 5, 6)), Is.EqualTo("""{"Left" : 1,"Top" : 2,"Right" : 3,"Bottom" : 4,"Front" : 5,"Back" : 6}"""));

    [Test] public void ReadOnlyLine3D_DoesNotWriteLength() => Assert.That(JsonCodec.ToJson(new ReadOnlyLine3D(P(0, 0, 0), P(3, 4, 12))), Does.Not.Contain("Length"));
    [Test] public void Prism_DoesNotWriteItsBase()         => Assert.That(JsonCodec.ToJson(new HexagonalPrism(P(1, 2, 3), 3, 4)),           Does.Not.Contain("Base"));
}
