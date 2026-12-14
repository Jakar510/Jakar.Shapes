// Jakar.Shapes.Benchmarks
// 12/13/2026

using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Engines;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Toolchains.InProcess.Emit;
using Jakar.Shapes;
using Jakar.Shapes.Interfaces;



namespace Jakar.Shapes.Benchmarks;


/// <summary>
/// Each benchmark walks <see cref="COUNT"/> shapes by <see langword="ref readonly"/>, the way Jakar.Graphs consumes them, and folds the
/// results into one value so nothing is optimised away. Times are per <see cref="COUNT"/> operations.
/// </summary>
[MemoryDiagnoser]
[Config(typeof(ShapeBenchmarks.InProcessConfig))]
public class ShapeBenchmarks
{
    /// <summary> BenchmarkDotNet 0.15.8 cannot generate a net11.0 project, so run in-process. </summary>
    public sealed class InProcessConfig : ManualConfig
    {
        public InProcessConfig() => AddJob(Job.Default.WithStrategy(RunStrategy.Throughput).WithLaunchCount(1).WithWarmupCount(4).WithIterationCount(12).WithToolchain(InProcessEmitToolchain.Instance));
    }


    private const int COUNT = 1024;

    private ReadOnlyPoint[]      _points2D       = [];
    private ReadOnlyRectangle[]  _rectangles     = [];
    private Circle[]             _circles        = [];
    private Triangle[]           _triangles      = [];
    private Hexagon[]            _hexagons       = [];
    private ReadOnlyPoint3D[]    _points3D       = [];
    private ReadOnlyBox[]        _boxes          = [];
    private Sphere[]             _spheres        = [];
    private Tetrahedron[]        _tetrahedra     = [];
    private Cube[]               _cubes          = [];
    private Frustum[]            _frusta         = [];
    private Dodecahedron[]       _dodecahedra    = [];
    private HexagonalPrism[]     _prisms         = [];
    private Spline3D             _spline;


    [GlobalSetup] public void Setup()
    {
        Random random = new(42);
        double R( double scale = 10 ) => random.NextDouble() * scale;

        _points2D   = new ReadOnlyPoint[COUNT];
        _rectangles = new ReadOnlyRectangle[COUNT];
        _circles    = new Circle[COUNT];
        _triangles  = new Triangle[COUNT];
        _hexagons   = new Hexagon[COUNT];
        _points3D   = new ReadOnlyPoint3D[COUNT];
        _boxes      = new ReadOnlyBox[COUNT];
        _spheres    = new Sphere[COUNT];
        _tetrahedra = new Tetrahedron[COUNT];
        _cubes      = new Cube[COUNT];
        _frusta     = new Frustum[COUNT];
        _dodecahedra = new Dodecahedron[COUNT];
        _prisms     = new HexagonalPrism[COUNT];

        for ( int i = 0; i < COUNT; i++ )
        {
            _points2D[i]   = new ReadOnlyPoint(R(), R());
            _rectangles[i] = new ReadOnlyRectangle(R(), R(), R(5) + 1, R(5) + 1);
            _circles[i]    = new Circle(new ReadOnlyPoint(R(), R()), R(3) + 0.5);
            _triangles[i]  = new Triangle(new ReadOnlyPoint(R(), R()), new ReadOnlyPoint(R(), R()), new ReadOnlyPoint(R(), R()));
            _hexagons[i]   = new Hexagon(new ReadOnlyPoint(R(), R()), R(3) + 0.5, new Radians(R(1)));

            ReadOnlyPoint3D origin = new(R(), R(), R());
            _points3D[i]    = new ReadOnlyPoint3D(R(), R(), R());
            _boxes[i]       = new ReadOnlyBox(R(), R(), R(), R(5) + 1, R(5) + 1, R(5) + 1);
            _spheres[i]     = new Sphere(origin, R(3) + 0.5);
            _tetrahedra[i]  = new Tetrahedron(origin, origin + new ReadOnlyPoint3D(R(3) + 1, 0, 0), origin + new ReadOnlyPoint3D(0, R(3) + 1, 0), origin + new ReadOnlyPoint3D(0, 0, R(3) + 1));
            _cubes[i]       = Cube.FromEdge(origin, R(3) + 0.5);
            Cube c          = _cubes[i];
            _frusta[i]      = Frustum.Create(c.A, c.B, c.C, c.D, c.E, c.F, c.G, c.H);
            _dodecahedra[i] = Dodecahedron.FromEdgeLength(origin, R(3) + 0.5);
            _prisms[i]      = HexagonalPrism.FromSideLength(origin, R(3) + 0.5, R(3) + 0.5);
        }

        _spline = new Spline3D(_points3D);
    }


    // ---- 2D --------------------------------------------------------------------------------------------------

    [Benchmark] public double Point2D_DistanceTo()
    {
        double total = 0;
        ReadOnlySpan<ReadOnlyPoint> points = _points2D;
        for ( int i = 1; i < points.Length; i++ ) { total += points[i].DistanceTo(points[i - 1]); }
        return total;
    }

    [Benchmark] public double Point2D_Add()
    {
        ReadOnlyPoint sum = ReadOnlyPoint.Zero;
        foreach ( ref readonly ReadOnlyPoint p in _points2D.AsSpan() ) { sum = sum + p; }
        return sum.X + sum.Y;
    }

    [Benchmark] public double Rectangle_Union()
    {
        ReadOnlySpan<ReadOnlyRectangle> rectangles = _rectangles;
        ReadOnlyRectangle               union      = rectangles[0];
        for ( int i = 1; i < rectangles.Length; i++ ) { union = union.Union(rectangles[i]); }
        return union.Width;
    }

    [Benchmark] public int Rectangle_IntersectsWith()
    {
        int hits = 0;
        ReadOnlySpan<ReadOnlyRectangle> rectangles = _rectangles;
        for ( int i = 1; i < rectangles.Length; i++ ) { if ( rectangles[i].IntersectsWith(rectangles[i - 1]) ) { hits++; } }
        return hits;
    }

    [Benchmark] public int Rectangle_ContainsPoint()
    {
        int hits = 0;
        ReadOnlySpan<ReadOnlyPoint> points = _points2D;
        ReadOnlySpan<ReadOnlyRectangle> rectangles = _rectangles;
        for ( int i = 0; i < rectangles.Length; i++ ) { if ( rectangles[i].Contains(points[i]) ) { hits++; } }
        return hits;
    }

    [Benchmark] public int Circle_Intersects()
    {
        int hits = 0;
        ReadOnlySpan<Circle> circles = _circles;
        for ( int i = 1; i < circles.Length; i++ ) { if ( circles[i].Intersects(circles[i - 1]) ) { hits++; } }
        return hits;
    }

    [Benchmark] public double Triangle_Area()
    {
        double total = 0;
        foreach ( ref readonly Triangle t in _triangles.AsSpan() ) { total += t.Area(); }
        return total;
    }

    [Benchmark] public int Hexagon_Contains()
    {
        int hits = 0;
        ReadOnlySpan<ReadOnlyPoint> points = _points2D;
        ReadOnlySpan<Hexagon> hexagons = _hexagons;
        for ( int i = 0; i < hexagons.Length; i++ ) { if ( hexagons[i].Contains(points[i]) ) { hits++; } }
        return hits;
    }


    // ---- 3D --------------------------------------------------------------------------------------------------

    [Benchmark] public double Point3D_Cross()
    {
        double total = 0;
        ReadOnlySpan<ReadOnlyPoint3D> points = _points3D;
        for ( int i = 1; i < points.Length; i++ ) { total += points[i].Cross(points[i - 1]).Z; }
        return total;
    }

    [Benchmark] public double Box_Union()
    {
        ReadOnlySpan<ReadOnlyBox> boxes = _boxes;
        ReadOnlyBox               union = boxes[0];
        for ( int i = 1; i < boxes.Length; i++ ) { union = union.Union(boxes[i]); }
        return union.Width;
    }

    [Benchmark] public int Box_ContainsPoint()
    {
        int hits = 0;
        ReadOnlySpan<ReadOnlyPoint3D> points = _points3D;
        ReadOnlySpan<ReadOnlyBox> boxes = _boxes;
        for ( int i = 0; i < boxes.Length; i++ ) { if ( boxes[i].Contains(points[i]) ) { hits++; } }
        return hits;
    }

    [Benchmark] public int Sphere_Intersects()
    {
        int hits = 0;
        ReadOnlySpan<Sphere> spheres = _spheres;
        for ( int i = 1; i < spheres.Length; i++ ) { if ( spheres[i].Intersects(spheres[i - 1]) ) { hits++; } }
        return hits;
    }

    [Benchmark] public double Tetrahedron_Volume()
    {
        double total = 0;
        foreach ( ref readonly Tetrahedron t in _tetrahedra.AsSpan() ) { total += t.Volume(); }
        return total;
    }

    [Benchmark] public double Cube_Volume()
    {
        double total = 0;
        foreach ( ref readonly Cube c in _cubes.AsSpan() ) { total += c.Volume(); }
        return total;
    }

    [Benchmark] public double Cube_Volume_Generic()
    {
        double total = 0;
        foreach ( ref readonly Cube c in _cubes.AsSpan() ) { total += GenericVolume(c); }
        return total;
    }

    [Benchmark] public double Cube_SurfaceArea()
    {
        double total = 0;
        foreach ( ref readonly Cube c in _cubes.AsSpan() ) { total += c.SurfaceArea(); }
        return total;
    }

    [Benchmark] public int Cube_Contains()
    {
        int hits = 0;
        ReadOnlySpan<ReadOnlyPoint3D> points = _points3D;
        ReadOnlySpan<Cube> cubes = _cubes;
        for ( int i = 0; i < cubes.Length; i++ ) { if ( cubes[i].Contains(points[i]) ) { hits++; } }
        return hits;
    }

    [Benchmark] public int Cube_IsCube()
    {
        int hits = 0;
        foreach ( ref readonly Cube c in _cubes.AsSpan() ) { if ( c.IsCube() ) { hits++; } }
        return hits;
    }

    [Benchmark] public double Cube_Rotate()
    {
        double     total    = 0;
        Rotation3D rotation = new(new Radians(0.3), new Radians(0.2), new Radians(0.1));
        foreach ( ref readonly Cube c in _cubes.AsSpan() ) { total += c.Rotate(rotation).A.X; }
        return total;
    }

    [Benchmark] public double Cube_AddOffset()
    {
        double total = 0;
        foreach ( ref readonly Cube c in _cubes.AsSpan() ) { total += ( c + ( 1.0, 2.0, 3.0 ) ).H.Z; }
        return total;
    }

    [Benchmark] public int Frustum_IsFrustum()
    {
        int hits = 0;
        foreach ( ref readonly Frustum f in _frusta.AsSpan() ) { if ( f.IsFrustum() ) { hits++; } }
        return hits;
    }

    [Benchmark] public double Dodecahedron_Volume()
    {
        double total = 0;
        foreach ( ref readonly Dodecahedron d in _dodecahedra.AsSpan() ) { total += d.Volume(); }
        return total;
    }

    [Benchmark] public int Dodecahedron_Contains()
    {
        int hits = 0;
        ReadOnlySpan<ReadOnlyPoint3D> points = _points3D;
        ReadOnlySpan<Dodecahedron> dodecahedra = _dodecahedra;
        for ( int i = 0; i < dodecahedra.Length; i++ ) { if ( dodecahedra[i].Contains(points[i]) ) { hits++; } }
        return hits;
    }

    [Benchmark] public int Prism_Contains()
    {
        int hits = 0;
        ReadOnlySpan<ReadOnlyPoint3D> points = _points3D;
        ReadOnlySpan<HexagonalPrism> prisms = _prisms;
        for ( int i = 0; i < prisms.Length; i++ ) { if ( prisms[i].Contains(points[i]) ) { hits++; } }
        return hits;
    }

    [Benchmark] public double Spline3D_PathLength() => _spline.PathLength(closed: true);


    private static double GenericVolume<THexahedron>( THexahedron self )
        where THexahedron : struct, IHexahedron<THexahedron> => self.Volume();
}
