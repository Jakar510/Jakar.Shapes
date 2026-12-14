// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes;


/// <summary> Vertices of the five Platonic solids with circumradius 1, centred on the origin. </summary>
internal static class UnitPolyhedra
{
    private static readonly double __phi = ( 1 + Math.Sqrt(5) ) / 2;

    private static readonly ReadOnlyPoint3D[] __tetrahedron  = Normalize([new(1, 1, 1), new(1, -1, -1), new(-1, 1, -1), new(-1, -1, 1)]);
    private static readonly ReadOnlyPoint3D[] __hexahedron   = Normalize([new(-1, -1, -1), new(1, -1, -1), new(1, 1, -1), new(-1, 1, -1), new(-1, -1, 1), new(1, -1, 1), new(1, 1, 1), new(-1, 1, 1)]);
    private static readonly ReadOnlyPoint3D[] __octahedron   = [new(1, 0, 0), new(-1, 0, 0), new(0, 1, 0), new(0, -1, 0), new(0, 0, 1), new(0, 0, -1)];
    private static readonly ReadOnlyPoint3D[] __dodecahedron = Normalize(CreateDodecahedron());
    private static readonly ReadOnlyPoint3D[] __icosahedron  = Normalize(CreateIcosahedron());


    public static ReadOnlySpan<ReadOnlyPoint3D> Tetrahedron  => __tetrahedron;
    public static ReadOnlySpan<ReadOnlyPoint3D> Hexahedron   => __hexahedron;
    public static ReadOnlySpan<ReadOnlyPoint3D> Octahedron   => __octahedron;
    public static ReadOnlySpan<ReadOnlyPoint3D> Dodecahedron => __dodecahedron;
    public static ReadOnlySpan<ReadOnlyPoint3D> Icosahedron  => __icosahedron;


    private static ReadOnlyPoint3D[] CreateDodecahedron()
    {
        double            a      = 1 / __phi;
        double            b      = __phi;
        ReadOnlyPoint3D[] points = new ReadOnlyPoint3D[20];
        int               i      = 0;

        foreach ( int x in (ReadOnlySpan<int>)[-1, 1] )
        {
            foreach ( int y in (ReadOnlySpan<int>)[-1, 1] )
            {
                foreach ( int z in (ReadOnlySpan<int>)[-1, 1] ) { points[i++] = new ReadOnlyPoint3D(x, y, z); }

                points[i++] = new ReadOnlyPoint3D(0,     x * a, y * b);
                points[i++] = new ReadOnlyPoint3D(x * a, y * b, 0);
                points[i++] = new ReadOnlyPoint3D(x * b, 0,     y * a);
            }
        }

        return points;
    }

    private static ReadOnlyPoint3D[] CreateIcosahedron()
    {
        ReadOnlyPoint3D[] points = new ReadOnlyPoint3D[12];
        int               i      = 0;

        foreach ( int x in (ReadOnlySpan<int>)[-1, 1] )
        {
            foreach ( int y in (ReadOnlySpan<int>)[-1, 1] )
            {
                points[i++] = new ReadOnlyPoint3D(0,         x,         y * __phi);
                points[i++] = new ReadOnlyPoint3D(x,         y * __phi, 0);
                points[i++] = new ReadOnlyPoint3D(x * __phi, 0,         y);
            }
        }

        return points;
    }

    private static ReadOnlyPoint3D[] Normalize( ReadOnlyPoint3D[] points )
    {
        for ( int i = 0; i < points.Length; i++ ) { points[i] = points[i] / points[i].Magnitude(); }

        return points;
    }
}
