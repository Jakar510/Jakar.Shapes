// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

using static Jakar.Shapes.Shapes3D;



namespace Jakar.Shapes;


public static class RegularPolyhedra
{
    /// <summary> The most vertices any Platonic solid has (the dodecahedron), for sizing buffers. </summary>
    public const int MAX_VERTICES = 20;

    /// <summary> The most edges any Platonic solid has (the dodecahedron and icosahedron), for sizing buffers. </summary>
    public const int MAX_EDGES = 30;


    /// <summary> Edge length of the solid with circumradius 1. </summary>
    public static double UnitEdgeLength<TPolyhedron>()
        where TPolyhedron : struct, IRegularPolyhedron<TPolyhedron> => Table<TPolyhedron>.UnitEdge;


    extension<TPolyhedron>( TPolyhedron self )
        where TPolyhedron : struct, IRegularPolyhedron<TPolyhedron>
    {
        public void Deconstruct( out ReadOnlyPoint3D center, out double circumradius )                          => ( center, circumradius ) = ( self.Center, self.Circumradius );
        public void Deconstruct( out ReadOnlyPoint3D center, out double circumradius, out Rotation3D rotation ) => ( center, circumradius, rotation ) = ( self.Center, self.Circumradius, self.Rotation );


        /// <summary> Writes the vertices into <paramref name="destination"/>, which needs room for <c>VertexCount</c> points (at most <see cref="MAX_VERTICES"/>). </summary>
        public ReadOnlySpan<ReadOnlyPoint3D> Vertices( Span<ReadOnlyPoint3D> destination )
        {
            ReadOnlySpan<ReadOnlyPoint3D> unit = TPolyhedron.UnitVertices;
            if ( destination.Length < unit.Length ) { throw new ArgumentException($"{typeof(TPolyhedron).Name} has {unit.Length} vertices.", nameof(destination)); }

            RotationMatrix3D rotation = self.Rotation.ToMatrix();
            for ( int i = 0; i < unit.Length; i++ ) { destination[i] = self.Center + rotation.Apply(unit[i] * self.Circumradius); }

            return destination[..unit.Length];
        }

        /// <summary> Writes the edges into <paramref name="destination"/>, which needs room for <c>EdgeCount</c> lines (at most <see cref="MAX_EDGES"/>). </summary>
        public ReadOnlySpan<ReadOnlyLine3D> Edges( Span<ReadOnlyLine3D> destination )
        {
            (int First, int Second)[] edges = Table<TPolyhedron>.Edges;
            if ( destination.Length < edges.Length ) { throw new ArgumentException($"{typeof(TPolyhedron).Name} has {edges.Length} edges.", nameof(destination)); }

            Span<ReadOnlyPoint3D> vertices = stackalloc ReadOnlyPoint3D[MAX_VERTICES];
            vertices = vertices[..self.Vertices(vertices).Length];
            for ( int i = 0; i < edges.Length; i++ ) { destination[i] = new ReadOnlyLine3D(vertices[edges[i].First], vertices[edges[i].Second]); }

            return destination[..edges.Length];
        }


        public double EdgeLength() => self.Circumradius * Table<TPolyhedron>.UnitEdge;

        /// <summary> Distance from the centre to the middle of each face. </summary>
        public double Inradius() => self.Circumradius * Table<TPolyhedron>.UnitInradius;

        /// <summary> Distance from the centre to the middle of each edge. </summary>
        public double Midradius()
        {
            double half = self.EdgeLength() / 2;
            return Math.Sqrt(self.Circumradius * self.Circumradius - half * half);
        }

        /// <summary> Area of one face, a regular polygon with <c>2 * EdgeCount / FaceCount</c> sides. </summary>
        public double FaceArea()
        {
            int    sides = 2 * TPolyhedron.EdgeCount / TPolyhedron.FaceCount;
            double edge  = self.EdgeLength();
            return sides * edge * edge / ( 4 * Math.Tan(Math.PI / sides) );
        }
        public double SurfaceArea() => TPolyhedron.FaceCount * self.FaceArea();

        /// <summary> One pyramid per face, each with the face as its base and the inradius as its height. </summary>
        public double Volume() => self.SurfaceArea() * self.Inradius() / 3;

        public ReadOnlyPoint3D Centroid()            => self.Center;
        public Sphere          InscribedSphere()     => new(self.Center, self.Inradius());
        public Sphere          CircumscribedSphere() => new(self.Center, self.Circumradius);
        public Sphere          Midsphere()           => new(self.Center, self.Midradius());

        public ReadOnlyBox BoundingBox()
        {
            Span<ReadOnlyPoint3D> vertices = stackalloc ReadOnlyPoint3D[MAX_VERTICES];
            return ReadOnlyBox.Create<ReadOnlyPoint3D>(self.Vertices(vertices));
        }


        /// <summary> Whether <paramref name="point"/> is inside or on the solid: it must lie behind every face plane. </summary>
        public bool Contains( in ReadOnlyPoint3D point )
        {
            if ( self.Circumradius <= 0 ) { return false; }

            ReadOnlyPoint3D local = self.Rotation.ApplyInverse(point - self.Center) / self.Circumradius;
            double          limit = Table<TPolyhedron>.UnitInradius + TOLERANCE;
            foreach ( ReadOnlyPoint3D normal in Table<TPolyhedron>.FaceNormals )
            {
                if ( normal.Dot(local) > limit ) { return false; }
            }

            return true;
        }

        /// <summary> A quick test against the circumscribed sphere: true when the solids might touch, false when they certainly do not. </summary>
        public bool Intersects<TSphere>( TSphere sphere )
            where TSphere : struct, ISphere<TSphere> => self.Center.DistanceTo(sphere.Center) <= self.Circumradius + sphere.Radius + TOLERANCE;


        [Pure] public TPolyhedron Scale( double factor ) => TPolyhedron.Create(self.Center, self.Circumradius * factor, self.Rotation);
        [Pure] public TPolyhedron Grow( double  amount ) => TPolyhedron.Create(self.Center, self.Circumradius + amount, self.Rotation);
        [Pure] public TPolyhedron Translate( double xOffset, double yOffset, double zOffset ) => TPolyhedron.Create(new ReadOnlyPoint3D(self.Center.X + xOffset, self.Center.Y + yOffset, self.Center.Z + zOffset), self.Circumradius, self.Rotation);
        [Pure] public TPolyhedron MoveTo( in ReadOnlyPoint3D center )   => TPolyhedron.Create(center,      self.Circumradius, self.Rotation);
        [Pure] public TPolyhedron WithRotation( Rotation3D   rotation ) => TPolyhedron.Create(self.Center, self.Circumradius, rotation);
        [Pure] public TPolyhedron Round() => TPolyhedron.Create(self.Center.Round(), Math.Round(self.Circumradius), self.Rotation);
        [Pure] public TPolyhedron Floor() => TPolyhedron.Create(self.Center.Floor(), Math.Floor(self.Circumradius), self.Rotation);
        [Pure] public TPolyhedron Abs()   => TPolyhedron.Create(self.Center.Abs(),   Math.Abs(self.Circumradius),   self.Rotation);


        public bool IsFinite()   => self.Center.IsFinite()   && double.IsFinite(self.Circumradius);
        public bool IsInfinity() => self.Center.IsInfinity() || double.IsInfinity(self.Circumradius);
        public bool IsInteger()  => self.Center.IsInteger()  && double.IsInteger(self.Circumradius);
        public bool IsNaN()      => self.Center.IsNaN()      || double.IsNaN(self.Circumradius);
        public bool IsNegative() => self.Circumradius < 0;
        public bool IsPositive() => self.Circumradius > 0;
        public bool IsZero()     => self.Center.IsZero() && self.Circumradius is 0;
        public bool IsValid()    => !self.IsNaN() && self.IsFinite() && self.Circumradius > 0;
    }



    /// <summary> Measurements of the unit solid, worked out once per type from its vertices. </summary>
    private static class Table<TPolyhedron>
        where TPolyhedron : struct, IRegularPolyhedron<TPolyhedron>
    {
        public static readonly double                    UnitEdge;
        public static readonly double                    UnitInradius;
        public static readonly ReadOnlyPoint3D[]         FaceNormals;
        public static readonly (int First, int Second)[] Edges;


        static Table()
        {
            ReadOnlySpan<ReadOnlyPoint3D> vertices = TPolyhedron.UnitVertices;

            double edge = double.MaxValue;
            for ( int i = 0; i < vertices.Length; i++ )
            {
                for ( int j = i + 1; j < vertices.Length; j++ ) { edge = Math.Min(edge, vertices[i].DistanceTo(vertices[j])); }
            }

            List<(int, int)> edges = new(TPolyhedron.EdgeCount);
            for ( int i = 0; i < vertices.Length; i++ )
            {
                for ( int j = i + 1; j < vertices.Length; j++ )
                {
                    if ( NearlyEqual(vertices[i].DistanceTo(vertices[j]), edge) ) { edges.Add(( i, j )); }
                }
            }

            // A face plane is one through three vertices with every vertex on or behind it.
            List<ReadOnlyPoint3D> normals  = new(TPolyhedron.FaceCount);
            double                inradius = 0;
            for ( int i = 0; i < vertices.Length; i++ )
            {
                for ( int j = i + 1; j < vertices.Length; j++ )
                {
                    for ( int k = j + 1; k < vertices.Length; k++ )
                    {
                        ReadOnlyPoint3D normal = ( vertices[j] - vertices[i] ).Cross(vertices[k] - vertices[i]);
                        if ( normal.Magnitude() <= TOLERANCE ) { continue; }

                        normal = normal.Normalize();
                        double distance = normal.Dot(vertices[i]);
                        if ( distance < 0 )
                        {
                            normal   = -normal;
                            distance = -distance;
                        }

                        if ( distance <= TOLERANCE || !AllBehind(vertices, normal, distance) || Contains(normals, normal) ) { continue; }

                        normals.Add(normal);
                        inradius = distance;
                    }
                }
            }

            UnitEdge     = edge;
            UnitInradius = inradius;
            FaceNormals  = [.. normals];
            Edges        = [.. edges];
        }


        private static bool AllBehind( ReadOnlySpan<ReadOnlyPoint3D> vertices, in ReadOnlyPoint3D normal, double distance )
        {
            foreach ( ref readonly ReadOnlyPoint3D vertex in vertices )
            {
                if ( normal.Dot(vertex) > distance + 1e-9 ) { return false; }
            }

            return true;
        }

        private static bool Contains( List<ReadOnlyPoint3D> normals, in ReadOnlyPoint3D normal )
        {
            foreach ( ReadOnlyPoint3D existing in normals )
            {
                if ( existing.Dot(normal) > 1 - 1e-9 ) { return true; }
            }

            return false;
        }
    }
}
