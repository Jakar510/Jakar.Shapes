// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

using static Jakar.Shapes.Shapes3D;



namespace Jakar.Shapes;


public static partial class Hexahedrons
{
    public const int VERTICES = 8;
    public const int EDGES    = 12;
    public const int FACES    = 6;


    extension<THexahedron>( THexahedron self )
        where THexahedron : struct, IHexahedron<THexahedron>
    {
        public ReadOnlySpan<ReadOnlyPoint3D> Vertices( Span<ReadOnlyPoint3D> destination ) => Core<THexahedron>.Vertices(ref self, destination);
        /// <summary> The twelve edges: the bottom ring AB, BC, CD, DA, the top ring EF, FG, GH, HE, then the sides AE, BF, CG, DH. </summary>
        public ReadOnlySpan<ReadOnlyLine3D> Edges( Span<ReadOnlyLine3D> destination ) => Core<THexahedron>.Edges(ref self, destination);
        /// <summary> Volume by the divergence theorem over the six faces, each split into two triangles. Exact when the faces are planar. </summary>
        public double SignedVolume() => Core<THexahedron>.SignedVolume(ref self);
        public double Volume() => Core<THexahedron>.Volume(ref self);
        /// <summary> Sum of the face areas, each taken as half the cross product of its diagonals (exact for planar faces). </summary>
        public double SurfaceArea() => Core<THexahedron>.SurfaceArea(ref self);
        /// <summary> The average of the eight vertices. </summary>
        public ReadOnlyPoint3D Centroid() => Core<THexahedron>.Centroid(ref self);
        public ReadOnlyBox BoundingBox() => Core<THexahedron>.BoundingBox(ref self);
        /// <summary> Opposite edges of every face are equal and parallel: AB = DC = EF = HG, AD = BC = EH = FG and AE = BF = CG = DH. </summary>
        public bool IsParallelepiped() => Core<THexahedron>.IsParallelepiped(ref self);
        /// <summary> A parallelepiped whose three edge lengths are equal: every face is a rhombus. </summary>
        public bool IsRhombohedron() => Core<THexahedron>.IsRhombohedron(ref self);
        /// <summary> A parallelepiped whose edges meet at right angles: every face is a rectangle. </summary>
        public bool IsCuboid() => Core<THexahedron>.IsCuboid(ref self);
        public bool IsCube() => Core<THexahedron>.IsCube(ref self);
        /// <summary>
        /// The ends ABCD and EFGH are planar and parallel, and each top edge is parallel to the bottom edge below it, so every
        /// side face is a trapezoid. A prism (equal ends) passes too, just as a parallelogram counts as a trapezoid.
        /// </summary>
        public bool IsFrustum() => Core<THexahedron>.IsFrustum(ref self);
        /// <summary> Whether <paramref name="point"/> is inside or on the solid. Assumes the hexahedron is convex with planar faces. </summary>
        public bool Contains( in ReadOnlyPoint3D point ) => Core<THexahedron>.Contains(ref self, in point);
        /// <summary> Scales about the centroid. </summary>
        [Pure] public THexahedron Scale( double factor ) => Core<THexahedron>.Scale(ref self, factor);
        [Pure] public THexahedron Translate( double xOffset, double yOffset, double zOffset ) => Core<THexahedron>.Translate(ref self, xOffset, yOffset, zOffset);
        [Pure] public THexahedron Rotate( in Rotation3D rotation ) => Core<THexahedron>.Rotate(ref self, rotation);
        [Pure] public THexahedron Rotate( in Rotation3D rotation, in ReadOnlyPoint3D origin ) => Core<THexahedron>.Rotate(ref self, rotation, in origin);
        [Pure] public THexahedron Round() => Core<THexahedron>.Round(ref self);
        [Pure] public THexahedron Floor() => Core<THexahedron>.Floor(ref self);
        [Pure] public THexahedron Abs() => Core<THexahedron>.Abs(ref self);
        public bool IsFinite() => Core<THexahedron>.IsFinite(ref self);
        public bool IsInfinity() => Core<THexahedron>.IsInfinity(ref self);
        public bool IsInteger() => Core<THexahedron>.IsInteger(ref self);
        public bool IsNaN() => Core<THexahedron>.IsNaN(ref self);
        public bool IsNegative() => Core<THexahedron>.IsNegative(ref self);
        public bool IsPositive() => Core<THexahedron>.IsPositive(ref self);
        public bool IsZero() => Core<THexahedron>.IsZero(ref self);
        /// <summary> Finite, with a volume greater than zero. </summary>
        public bool IsValid() => Core<THexahedron>.IsValid(ref self);
    }


    /// <summary> The shared implementations. They take the shape by <see langword="ref"/>, so member reads never make defensive copies of it. </summary>
    private static class Core<THexahedron>
        where THexahedron : struct, IHexahedron<THexahedron>
    {
        public static ReadOnlySpan<ReadOnlyPoint3D> Vertices( scoped ref THexahedron self, Span<ReadOnlyPoint3D> destination )
        {
            if ( destination.Length < VERTICES ) { throw new ArgumentException($"A hexahedron has {VERTICES} vertices.", nameof(destination)); }

            destination[0] = self.A;
            destination[1] = self.B;
            destination[2] = self.C;
            destination[3] = self.D;
            destination[4] = self.E;
            destination[5] = self.F;
            destination[6] = self.G;
            destination[7] = self.H;
            return destination[..VERTICES];
        }

        /// <summary> The twelve edges: the bottom ring AB, BC, CD, DA, the top ring EF, FG, GH, HE, then the sides AE, BF, CG, DH. </summary>
        public static ReadOnlySpan<ReadOnlyLine3D> Edges( scoped ref THexahedron self, Span<ReadOnlyLine3D> destination )
        {
            if ( destination.Length < EDGES ) { throw new ArgumentException($"A hexahedron has {EDGES} edges.", nameof(destination)); }

            destination[0]  = new ReadOnlyLine3D(self.A, self.B);
            destination[1]  = new ReadOnlyLine3D(self.B, self.C);
            destination[2]  = new ReadOnlyLine3D(self.C, self.D);
            destination[3]  = new ReadOnlyLine3D(self.D, self.A);
            destination[4]  = new ReadOnlyLine3D(self.E, self.F);
            destination[5]  = new ReadOnlyLine3D(self.F, self.G);
            destination[6]  = new ReadOnlyLine3D(self.G, self.H);
            destination[7]  = new ReadOnlyLine3D(self.H, self.E);
            destination[8]  = new ReadOnlyLine3D(self.A, self.E);
            destination[9]  = new ReadOnlyLine3D(self.B, self.F);
            destination[10] = new ReadOnlyLine3D(self.C, self.G);
            destination[11] = new ReadOnlyLine3D(self.D, self.H);
            return destination[..EDGES];
        }


        /// <summary> Volume by the divergence theorem over the six faces, each split into two triangles. Exact when the faces are planar. </summary>
        public static double SignedVolume( ref THexahedron self )
        {
            ReadOnlyPoint3D a = self.A, b = self.B, c = self.C, d = self.D, e = self.E, f = self.F, g = self.G, h = self.H;
            return ( FaceVolume(d, c, b, a) + FaceVolume(e, f, g, h) + FaceVolume(a, b, f, e) + FaceVolume(b, c, g, f) + FaceVolume(c, d, h, g) + FaceVolume(d, a, e, h) ) / 6;
        }
        public static double Volume( ref THexahedron self ) => Math.Abs(SignedVolume(ref self));

        /// <summary> Sum of the face areas, each taken as half the cross product of its diagonals (exact for planar faces). </summary>
        public static double SurfaceArea( ref THexahedron self )
        {
            ReadOnlyPoint3D a = self.A, b = self.B, c = self.C, d = self.D, e = self.E, f = self.F, g = self.G, h = self.H;
            return QuadArea(d, c, b, a) + QuadArea(e, f, g, h) + QuadArea(a, b, f, e) + QuadArea(b, c, g, f) + QuadArea(c, d, h, g) + QuadArea(d, a, e, h);
        }

        /// <summary> The average of the eight vertices. </summary>
        public static ReadOnlyPoint3D Centroid( ref THexahedron self ) => ( self.A + self.B + self.C + self.D + self.E + self.F + self.G + self.H ) / 8;

        public static ReadOnlyBox BoundingBox( ref THexahedron self ) => ReadOnlyBox.Create<ReadOnlyPoint3D>(self.A, self.B, self.C, self.D, self.E, self.F, self.G, self.H);


        /// <summary> Opposite edges of every face are equal and parallel: AB = DC = EF = HG, AD = BC = EH = FG and AE = BF = CG = DH. </summary>
        public static bool IsParallelepiped( ref THexahedron self )
        {
            ReadOnlyPoint3D u     = self.B - self.A;
            ReadOnlyPoint3D v     = self.D - self.A;
            ReadOnlyPoint3D w     = self.E - self.A;
            double          scale = Math.Max(1.0, Math.Max(u.Magnitude(), Math.Max(v.Magnitude(), w.Magnitude())));

            return Same(u, self.C - self.D, scale) && Same(u, self.F - self.E, scale) && Same(u, self.G - self.H, scale) &&
                   Same(v, self.C - self.B, scale) && Same(v, self.H - self.E, scale) && Same(v, self.G - self.F, scale) &&
                   Same(w, self.F - self.B, scale) && Same(w, self.G - self.C, scale) && Same(w, self.H - self.D, scale);
        }

        /// <summary> A parallelepiped whose three edge lengths are equal: every face is a rhombus. </summary>
        public static bool IsRhombohedron( ref THexahedron self )
        {
            if ( !IsParallelepiped(ref self) ) { return false; }

            double u = self.A.DistanceTo(self.B);
            return NearlyEqual(u, self.A.DistanceTo(self.D)) && NearlyEqual(u, self.A.DistanceTo(self.E));
        }

        /// <summary> A parallelepiped whose edges meet at right angles: every face is a rectangle. </summary>
        public static bool IsCuboid( ref THexahedron self )
        {
            if ( !IsParallelepiped(ref self) ) { return false; }

            ReadOnlyPoint3D u = self.B - self.A;
            ReadOnlyPoint3D v = self.D - self.A;
            ReadOnlyPoint3D w = self.E - self.A;
            return Perpendicular(u, v) && Perpendicular(v, w) && Perpendicular(u, w);
        }

        public static bool IsCube( ref THexahedron self ) => IsCuboid(ref self) && IsRhombohedron(ref self);

        /// <summary>
        /// The ends ABCD and EFGH are planar and parallel, and each top edge is parallel to the bottom edge below it, so every
        /// side face is a trapezoid. A prism (equal ends) passes too, just as a parallelogram counts as a trapezoid.
        /// </summary>
        public static bool IsFrustum( ref THexahedron self )
        {
            ReadOnlyPoint3D bottom = ( self.C - self.A ).Cross(self.D - self.B);
            ReadOnlyPoint3D top    = ( self.G - self.E ).Cross(self.H - self.F);
            if ( bottom.Magnitude() <= TOLERANCE || top.Magnitude() <= TOLERANCE ) { return false; }

            return Coplanar(self.A, self.B, self.C, self.D) && Coplanar(self.E, self.F, self.G, self.H) && Parallel(bottom, top) &&
                   Parallel(self.B - self.A, self.F - self.E) && Parallel(self.C - self.B, self.G - self.F) && Parallel(self.D - self.C, self.H - self.G) && Parallel(self.A - self.D, self.E - self.H);
        }


        /// <summary> Whether <paramref name="point"/> is inside or on the solid. Assumes the hexahedron is convex with planar faces. </summary>
        public static bool Contains( ref THexahedron self, in ReadOnlyPoint3D point )
        {
            ReadOnlyPoint3D a = self.A, b = self.B, c = self.C, d = self.D, e = self.E, f = self.F, g = self.G, h = self.H;
            double volume = ( FaceVolume(d, c, b, a) + FaceVolume(e, f, g, h) + FaceVolume(a, b, f, e) + FaceVolume(b, c, g, f) + FaceVolume(c, d, h, g) + FaceVolume(d, a, e, h) ) / 6;
            if ( Math.Abs(volume) <= TOLERANCE ) { return false; }

            double sign = Math.Sign(volume);
            return Inside(d, c, b, a, point, sign) && Inside(e, f, g, h, point, sign) && Inside(a, b, f, e, point, sign) &&
                   Inside(b, c, g, f, point, sign) && Inside(c, d, h, g, point, sign) && Inside(d, a, e, h, point, sign);
        }


        /// <summary> Scales about the centroid. </summary>
        [Pure] public static THexahedron Scale( ref THexahedron self, double factor )
        {
            ReadOnlyPoint3D o = Centroid(ref self);
            return THexahedron.Create(o + ( self.A - o ) * factor, o + ( self.B - o ) * factor, o + ( self.C - o ) * factor, o + ( self.D - o ) * factor,
                                      o + ( self.E - o ) * factor, o + ( self.F - o ) * factor, o + ( self.G - o ) * factor, o + ( self.H - o ) * factor);
        }
        [Pure] public static THexahedron Translate( ref THexahedron self, double xOffset, double yOffset, double zOffset ) => self + ( xOffset, yOffset, zOffset );
        [Pure] public static THexahedron Rotate( ref THexahedron self, in Rotation3D rotation ) => Rotate(ref self, rotation, Centroid(ref self));
        [Pure] public static THexahedron Rotate( ref THexahedron self, in Rotation3D rotation, in ReadOnlyPoint3D origin ) =>
            Rotate(ref self, rotation.ToMatrix(), origin);
        [Pure] public static THexahedron Rotate( ref THexahedron self, in RotationMatrix3D m, in ReadOnlyPoint3D origin ) =>
            THexahedron.Create(m.Apply(self.A, origin), m.Apply(self.B, origin), m.Apply(self.C, origin), m.Apply(self.D, origin),
                               m.Apply(self.E, origin), m.Apply(self.F, origin), m.Apply(self.G, origin), m.Apply(self.H, origin));
        [Pure] public static THexahedron Round( ref THexahedron self ) => THexahedron.Create(self.A.Round(), self.B.Round(), self.C.Round(), self.D.Round(), self.E.Round(), self.F.Round(), self.G.Round(), self.H.Round());
        [Pure] public static THexahedron Floor( ref THexahedron self ) => THexahedron.Create(self.A.Floor(), self.B.Floor(), self.C.Floor(), self.D.Floor(), self.E.Floor(), self.F.Floor(), self.G.Floor(), self.H.Floor());
        [Pure] public static THexahedron Abs( ref THexahedron self )   => THexahedron.Create(self.A.Abs(),   self.B.Abs(),   self.C.Abs(),   self.D.Abs(),   self.E.Abs(),   self.F.Abs(),   self.G.Abs(),   self.H.Abs());


        public static bool IsFinite( ref THexahedron self )   => self.A.IsFinite()   && self.B.IsFinite()   && self.C.IsFinite()   && self.D.IsFinite()   && self.E.IsFinite()   && self.F.IsFinite()   && self.G.IsFinite()   && self.H.IsFinite();
        public static bool IsInfinity( ref THexahedron self ) => self.A.IsInfinity() || self.B.IsInfinity() || self.C.IsInfinity() || self.D.IsInfinity() || self.E.IsInfinity() || self.F.IsInfinity() || self.G.IsInfinity() || self.H.IsInfinity();
        public static bool IsInteger( ref THexahedron self )  => self.A.IsInteger()  && self.B.IsInteger()  && self.C.IsInteger()  && self.D.IsInteger()  && self.E.IsInteger()  && self.F.IsInteger()  && self.G.IsInteger()  && self.H.IsInteger();
        public static bool IsNaN( ref THexahedron self )      => self.A.IsNaN()      || self.B.IsNaN()      || self.C.IsNaN()      || self.D.IsNaN()      || self.E.IsNaN()      || self.F.IsNaN()      || self.G.IsNaN()      || self.H.IsNaN();
        public static bool IsNegative( ref THexahedron self ) => self.A.IsNegative() && self.B.IsNegative() && self.C.IsNegative() && self.D.IsNegative() && self.E.IsNegative() && self.F.IsNegative() && self.G.IsNegative() && self.H.IsNegative();
        public static bool IsPositive( ref THexahedron self ) => self.A.IsPositive() && self.B.IsPositive() && self.C.IsPositive() && self.D.IsPositive() && self.E.IsPositive() && self.F.IsPositive() && self.G.IsPositive() && self.H.IsPositive();
        public static bool IsZero( ref THexahedron self )     => self.A.IsZero()     && self.B.IsZero()     && self.C.IsZero()     && self.D.IsZero()     && self.E.IsZero()     && self.F.IsZero()     && self.G.IsZero()     && self.H.IsZero();

        /// <summary> Finite, with a volume greater than zero. </summary>
        public static bool IsValid( ref THexahedron self ) => !IsNaN(ref self) && IsFinite(ref self) && Volume(ref self) > TOLERANCE;


        // The six faces, each wound the same way round relative to the solid: DCBA, EFGH, ABFE, BCGF, CDHG, DAEH. They are unrolled
        // at each use rather than collected into an array, so no member allocates.
    }


    [MethodImpl(MethodImplOptions.AggressiveInlining)] private static double Triple( in ReadOnlyPoint3D a, in ReadOnlyPoint3D b, in ReadOnlyPoint3D c ) => a.Dot(b.Cross(c));
    [MethodImpl(MethodImplOptions.AggressiveInlining)] private static double FaceVolume( in ReadOnlyPoint3D p, in ReadOnlyPoint3D q, in ReadOnlyPoint3D r, in ReadOnlyPoint3D s ) => Triple(p, q, r) + Triple(p, r, s);

    private static bool Inside( in ReadOnlyPoint3D p, in ReadOnlyPoint3D q, in ReadOnlyPoint3D r, in ReadOnlyPoint3D s, in ReadOnlyPoint3D point, double sign )
    {
        ReadOnlyPoint3D normal = ( r - p ).Cross(s - q);
        ReadOnlyPoint3D center = ( p + q + r + s ) / 4;
        return sign * normal.Dot(point - center) <= TOLERANCE * Math.Max(1.0, normal.Magnitude());
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)] private static double QuadArea( in ReadOnlyPoint3D p, in ReadOnlyPoint3D q, in ReadOnlyPoint3D r, in ReadOnlyPoint3D s ) => ( r - p ).Cross(s - q).Magnitude() / 2;

    private static bool Same( in ReadOnlyPoint3D left, in ReadOnlyPoint3D right, double scale ) => left.DistanceTo(right) <= TOLERANCE * scale;

    private static bool Parallel( in ReadOnlyPoint3D left, in ReadOnlyPoint3D right )
    {
        double scale = left.Magnitude() * right.Magnitude();
        return scale > 0 && left.Cross(right).Magnitude() <= 1e-6 * scale;
    }

    private static bool Perpendicular( in ReadOnlyPoint3D left, in ReadOnlyPoint3D right ) => Math.Abs(left.Dot(right)) <= 1e-6 * left.Magnitude() * right.Magnitude();

    private static bool Coplanar( in ReadOnlyPoint3D a, in ReadOnlyPoint3D b, in ReadOnlyPoint3D c, in ReadOnlyPoint3D d )
    {
        ReadOnlyPoint3D ab    = b - a;
        ReadOnlyPoint3D ac    = c - a;
        ReadOnlyPoint3D ad    = d - a;
        double          scale = ab.Magnitude() * ac.Magnitude() * ad.Magnitude();
        return Math.Abs(ab.Dot(ac.Cross(ad))) <= 1e-6 * Math.Max(scale, TOLERANCE);
    }
}
