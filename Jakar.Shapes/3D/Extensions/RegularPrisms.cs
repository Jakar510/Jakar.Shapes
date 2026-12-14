// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

using static Jakar.Shapes.Shapes3D;



namespace Jakar.Shapes;


public static class RegularPrisms
{
    /// <summary> The most sides an end can have (the decagonal prism), for sizing buffers. </summary>
    public const int MAX_SIDES = RegularPolygons.MAX_SIDES;


    extension<TPrism>( TPrism self )
        where TPrism : struct, IRegularPrism<TPrism>
    {
        public void Deconstruct( out ReadOnlyPoint3D center, out double circumradius, out double height )                       => ( center, circumradius, height ) = ( self.Center, self.Circumradius, self.Height );
        public void Deconstruct( out ReadOnlyPoint3D center, out double circumradius, out double height, out Radians rotation ) => ( center, circumradius, height, rotation ) = ( self.Center, self.Circumradius, self.Height, self.Rotation );


        public int VertexCount => 2 * TPrism.SideCount;
        public int EdgeCount   => 3 * TPrism.SideCount;
        public int FaceCount   => TPrism.SideCount + 2;


        /// <summary> Writes the vertices of one end: the bottom (Z - Height / 2) or the top (Z + Height / 2). </summary>
        public ReadOnlySpan<ReadOnlyPoint3D> EndVertices( Span<ReadOnlyPoint3D> destination, bool top )
        {
            int sides = TPrism.SideCount;
            if ( destination.Length < sides ) { throw new ArgumentException($"Each end of {typeof(TPrism).Name} has {sides} vertices.", nameof(destination)); }

            double z = self.Center.Z + ( top
                                             ? self.Height / 2
                                             : -self.Height / 2 );
            for ( int i = 0; i < sides; i++ )
            {
                ( double sin, double cos ) = Math.SinCos(self.Rotation.Value + 2 * Math.PI * i / sides);
                destination[i] = new ReadOnlyPoint3D(self.Center.X + self.Circumradius * cos, self.Center.Y + self.Circumradius * sin, z);
            }

            return destination[..sides];
        }

        /// <summary> Writes every vertex: the bottom end, then the top end in the same order. </summary>
        public ReadOnlySpan<ReadOnlyPoint3D> Vertices( Span<ReadOnlyPoint3D> destination )
        {
            int sides = TPrism.SideCount;
            if ( destination.Length < 2 * sides ) { throw new ArgumentException($"{typeof(TPrism).Name} has {2 * sides} vertices.", nameof(destination)); }

            self.EndVertices(destination[..sides],  false);
            self.EndVertices(destination[sides..], true);
            return destination[..( 2 * sides )];
        }

        /// <summary> Writes every edge: the bottom ring, the top ring, then the sides joining them. </summary>
        public ReadOnlySpan<ReadOnlyLine3D> Edges( Span<ReadOnlyLine3D> destination )
        {
            int sides = TPrism.SideCount;
            if ( destination.Length < 3 * sides ) { throw new ArgumentException($"{typeof(TPrism).Name} has {3 * sides} edges.", nameof(destination)); }

            Span<ReadOnlyPoint3D> vertices = stackalloc ReadOnlyPoint3D[2 * MAX_SIDES];
            self.Vertices(vertices);
            for ( int i = 0; i < sides; i++ )
            {
                int next = ( i + 1 ) % sides;
                destination[i]             = new ReadOnlyLine3D(vertices[i],         vertices[next]);
                destination[sides + i]     = new ReadOnlyLine3D(vertices[sides + i], vertices[sides + next]);
                destination[2 * sides + i] = new ReadOnlyLine3D(vertices[i],         vertices[sides + i]);
            }

            return destination[..( 3 * sides )];
        }


        public double SideLength()  => 2 * self.Circumradius * Math.Sin(Math.PI / TPrism.SideCount);
        public double Apothem()     => self.Circumradius * Math.Cos(Math.PI / TPrism.SideCount);
        public double EndArea()     => 0.5 * TPrism.SideCount * self.Circumradius * self.Circumradius * Math.Sin(2 * Math.PI / TPrism.SideCount);
        public double LateralArea() => TPrism.SideCount * self.SideLength() * self.Height;
        public double SurfaceArea() => 2 * self.EndArea() + self.LateralArea();
        public double Volume()      => self.EndArea() * self.Height;

        public ReadOnlyPoint3D Centroid() => self.Center;

        public Sphere CircumscribedSphere() => new(self.Center, Math.Sqrt(self.Circumradius * self.Circumradius + self.Height * self.Height / 4));

        public ReadOnlyBox BoundingBox()
        {
            Span<ReadOnlyPoint3D> vertices = stackalloc ReadOnlyPoint3D[2 * MAX_SIDES];
            return ReadOnlyBox.Create<ReadOnlyPoint3D>(self.Vertices(vertices));
        }


        /// <summary> Whether <paramref name="point"/> is inside or on the prism: between the ends, and inside every side. </summary>
        public bool Contains( in ReadOnlyPoint3D point )
        {
            if ( Math.Abs(point.Z - self.Center.Z) > self.Height / 2 + TOLERANCE ) { return false; }

            int    sides   = TPrism.SideCount;
            double dx      = point.X - self.Center.X;
            double dy      = point.Y - self.Center.Y;
            double apothem = self.Apothem() + TOLERANCE;
            for ( int i = 0; i < sides; i++ )
            {
                // The outward normal of side i points midway between vertices i and i + 1.
                ( double sin, double cos ) = Math.SinCos(self.Rotation.Value + ( 2 * i + 1 ) * Math.PI / sides);
                if ( dx * cos + dy * sin > apothem ) { return false; }
            }

            return true;
        }


        [Pure] public TPrism Scale( double factor ) => TPrism.Create(self.Center, self.Circumradius * factor, self.Height * factor, self.Rotation);

        /// <summary> Moves every face outward by <paramref name="amount"/> along the circumradius and both ends. </summary>
        [Pure] public TPrism Grow( double amount ) => TPrism.Create(self.Center, self.Circumradius + amount, self.Height + 2 * amount, self.Rotation);
        [Pure] public TPrism Translate( double xOffset, double yOffset, double zOffset ) => TPrism.Create(new ReadOnlyPoint3D(self.Center.X + xOffset, self.Center.Y + yOffset, self.Center.Z + zOffset), self.Circumradius, self.Height, self.Rotation);
        [Pure] public TPrism MoveTo( in ReadOnlyPoint3D center ) => TPrism.Create(center, self.Circumradius, self.Height, self.Rotation);

        /// <summary> Turns the prism about its own axis. </summary>
        [Pure] public TPrism Rotate( Radians angle ) => TPrism.Create(self.Center, self.Circumradius, self.Height, Radians.Normalize(self.Rotation.Value + angle.Value));
        [Pure] public TPrism Round() => TPrism.Create(self.Center.Round(), Math.Round(self.Circumradius), Math.Round(self.Height), self.Rotation);
        [Pure] public TPrism Floor() => TPrism.Create(self.Center.Floor(), Math.Floor(self.Circumradius), Math.Floor(self.Height), self.Rotation);
        [Pure] public TPrism Abs()   => TPrism.Create(self.Center.Abs(),   Math.Abs(self.Circumradius),   Math.Abs(self.Height),   self.Rotation);


        public bool IsFinite()   => self.Center.IsFinite()   && double.IsFinite(self.Circumradius)   && double.IsFinite(self.Height);
        public bool IsInfinity() => self.Center.IsInfinity() || double.IsInfinity(self.Circumradius) || double.IsInfinity(self.Height);
        public bool IsInteger()  => self.Center.IsInteger()  && double.IsInteger(self.Circumradius)  && double.IsInteger(self.Height);
        public bool IsNaN()      => self.Center.IsNaN()      || double.IsNaN(self.Circumradius)      || double.IsNaN(self.Height);
        public bool IsNegative() => self.Circumradius < 0 || self.Height < 0;
        public bool IsPositive() => self.Circumradius > 0 && self.Height > 0;
        public bool IsZero()     => self.Center.IsZero() && self.Circumradius is 0 && self.Height is 0;
        public bool IsValid()    => !self.IsNaN() && self.IsFinite() && self.IsPositive();
    }
}
