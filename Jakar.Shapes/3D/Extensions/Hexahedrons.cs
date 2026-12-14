// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

using static Jakar.Shapes.Shapes3D;



namespace Jakar.Shapes;


public static class Hexahedrons
{
    public const int VERTICES = 8;
    public const int EDGES    = 12;
    public const int FACES    = 6;


    extension<THexahedron>( THexahedron self )
        where THexahedron : struct, IHexahedron<THexahedron>
    {
        public ReadOnlySpan<ReadOnlyPoint3D> Vertices( Span<ReadOnlyPoint3D> destination )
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
        public ReadOnlySpan<ReadOnlyLine3D> Edges( Span<ReadOnlyLine3D> destination )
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
        public double SignedVolume()
        {
            double total = 0;
            foreach ( (ReadOnlyPoint3D p, ReadOnlyPoint3D q, ReadOnlyPoint3D r, ReadOnlyPoint3D s) face in self.Faces() ) { total += Triple(face.p, face.q, face.r) + Triple(face.p, face.r, face.s); }

            return total / 6;
        }
        public double Volume() => Math.Abs(self.SignedVolume());

        /// <summary> Sum of the face areas, each taken as half the cross product of its diagonals (exact for planar faces). </summary>
        public double SurfaceArea()
        {
            double total = 0;
            foreach ( (ReadOnlyPoint3D p, ReadOnlyPoint3D q, ReadOnlyPoint3D r, ReadOnlyPoint3D s) face in self.Faces() ) { total += QuadArea(face.p, face.q, face.r, face.s); }

            return total;
        }

        /// <summary> The average of the eight vertices. </summary>
        public ReadOnlyPoint3D Centroid() => ( self.A + self.B + self.C + self.D + self.E + self.F + self.G + self.H ) / 8;

        public ReadOnlyBox BoundingBox() => ReadOnlyBox.Create<ReadOnlyPoint3D>(self.A, self.B, self.C, self.D, self.E, self.F, self.G, self.H);


        /// <summary> Opposite edges of every face are equal and parallel: AB = DC = EF = HG, AD = BC = EH = FG and AE = BF = CG = DH. </summary>
        public bool IsParallelepiped()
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
        public bool IsRhombohedron()
        {
            if ( !self.IsParallelepiped() ) { return false; }

            double u = self.A.DistanceTo(self.B);
            return NearlyEqual(u, self.A.DistanceTo(self.D)) && NearlyEqual(u, self.A.DistanceTo(self.E));
        }

        /// <summary> A parallelepiped whose edges meet at right angles: every face is a rectangle. </summary>
        public bool IsCuboid()
        {
            if ( !self.IsParallelepiped() ) { return false; }

            ReadOnlyPoint3D u = self.B - self.A;
            ReadOnlyPoint3D v = self.D - self.A;
            ReadOnlyPoint3D w = self.E - self.A;
            return Perpendicular(u, v) && Perpendicular(v, w) && Perpendicular(u, w);
        }

        public bool IsCube() => self.IsCuboid() && self.IsRhombohedron();

        /// <summary>
        /// The ends ABCD and EFGH are planar and parallel, and each top edge is parallel to the bottom edge below it, so every
        /// side face is a trapezoid. A prism (equal ends) passes too, just as a parallelogram counts as a trapezoid.
        /// </summary>
        public bool IsFrustum()
        {
            ReadOnlyPoint3D bottom = ( self.C - self.A ).Cross(self.D - self.B);
            ReadOnlyPoint3D top    = ( self.G - self.E ).Cross(self.H - self.F);
            if ( bottom.Magnitude() <= TOLERANCE || top.Magnitude() <= TOLERANCE ) { return false; }

            return Coplanar(self.A, self.B, self.C, self.D) && Coplanar(self.E, self.F, self.G, self.H) && Parallel(bottom, top) &&
                   Parallel(self.B - self.A, self.F - self.E) && Parallel(self.C - self.B, self.G - self.F) && Parallel(self.D - self.C, self.H - self.G) && Parallel(self.A - self.D, self.E - self.H);
        }


        /// <summary> Whether <paramref name="point"/> is inside or on the solid. Assumes the hexahedron is convex with planar faces. </summary>
        public bool Contains( in ReadOnlyPoint3D point )
        {
            double volume = self.SignedVolume();
            if ( Math.Abs(volume) <= TOLERANCE ) { return false; }

            double sign = Math.Sign(volume);
            foreach ( (ReadOnlyPoint3D p, ReadOnlyPoint3D q, ReadOnlyPoint3D r, ReadOnlyPoint3D s) face in self.Faces() )
            {
                ReadOnlyPoint3D normal = ( face.r - face.p ).Cross(face.s - face.q);
                ReadOnlyPoint3D center = ( face.p + face.q + face.r + face.s ) / 4;
                if ( sign * normal.Dot(point - center) > TOLERANCE * Math.Max(1.0, normal.Magnitude()) ) { return false; }
            }

            return true;
        }


        /// <summary> Scales about the centroid. </summary>
        [Pure] public THexahedron Scale( double factor )
        {
            ReadOnlyPoint3D o = self.Centroid();
            return THexahedron.Create(o + ( self.A - o ) * factor, o + ( self.B - o ) * factor, o + ( self.C - o ) * factor, o + ( self.D - o ) * factor,
                                      o + ( self.E - o ) * factor, o + ( self.F - o ) * factor, o + ( self.G - o ) * factor, o + ( self.H - o ) * factor);
        }
        [Pure] public THexahedron Translate( double xOffset, double yOffset, double zOffset ) => self + ( xOffset, yOffset, zOffset );
        [Pure] public THexahedron Rotate( Rotation3D rotation ) => self.Rotate(rotation, self.Centroid());
        [Pure] public THexahedron Rotate( Rotation3D rotation, in ReadOnlyPoint3D origin ) =>
            THexahedron.Create(rotation.Apply(self.A, origin), rotation.Apply(self.B, origin), rotation.Apply(self.C, origin), rotation.Apply(self.D, origin),
                               rotation.Apply(self.E, origin), rotation.Apply(self.F, origin), rotation.Apply(self.G, origin), rotation.Apply(self.H, origin));
        [Pure] public THexahedron Round() => THexahedron.Create(self.A.Round(), self.B.Round(), self.C.Round(), self.D.Round(), self.E.Round(), self.F.Round(), self.G.Round(), self.H.Round());
        [Pure] public THexahedron Floor() => THexahedron.Create(self.A.Floor(), self.B.Floor(), self.C.Floor(), self.D.Floor(), self.E.Floor(), self.F.Floor(), self.G.Floor(), self.H.Floor());
        [Pure] public THexahedron Abs()   => THexahedron.Create(self.A.Abs(),   self.B.Abs(),   self.C.Abs(),   self.D.Abs(),   self.E.Abs(),   self.F.Abs(),   self.G.Abs(),   self.H.Abs());


        public bool IsFinite()   => self.A.IsFinite()   && self.B.IsFinite()   && self.C.IsFinite()   && self.D.IsFinite()   && self.E.IsFinite()   && self.F.IsFinite()   && self.G.IsFinite()   && self.H.IsFinite();
        public bool IsInfinity() => self.A.IsInfinity() || self.B.IsInfinity() || self.C.IsInfinity() || self.D.IsInfinity() || self.E.IsInfinity() || self.F.IsInfinity() || self.G.IsInfinity() || self.H.IsInfinity();
        public bool IsInteger()  => self.A.IsInteger()  && self.B.IsInteger()  && self.C.IsInteger()  && self.D.IsInteger()  && self.E.IsInteger()  && self.F.IsInteger()  && self.G.IsInteger()  && self.H.IsInteger();
        public bool IsNaN()      => self.A.IsNaN()      || self.B.IsNaN()      || self.C.IsNaN()      || self.D.IsNaN()      || self.E.IsNaN()      || self.F.IsNaN()      || self.G.IsNaN()      || self.H.IsNaN();
        public bool IsNegative() => self.A.IsNegative() && self.B.IsNegative() && self.C.IsNegative() && self.D.IsNegative() && self.E.IsNegative() && self.F.IsNegative() && self.G.IsNegative() && self.H.IsNegative();
        public bool IsPositive() => self.A.IsPositive() && self.B.IsPositive() && self.C.IsPositive() && self.D.IsPositive() && self.E.IsPositive() && self.F.IsPositive() && self.G.IsPositive() && self.H.IsPositive();
        public bool IsZero()     => self.A.IsZero()     && self.B.IsZero()     && self.C.IsZero()     && self.D.IsZero()     && self.E.IsZero()     && self.F.IsZero()     && self.G.IsZero()     && self.H.IsZero();

        /// <summary> Finite, with a volume greater than zero. </summary>
        public bool IsValid() => !self.IsNaN() && self.IsFinite() && self.Volume() > TOLERANCE;


        /// <summary> The six faces, each wound the same way round relative to the solid: DCBA, EFGH, ABFE, BCGF, CDHG, DAEH. </summary>
        private (ReadOnlyPoint3D p, ReadOnlyPoint3D q, ReadOnlyPoint3D r, ReadOnlyPoint3D s)[] Faces() =>
        [
            (self.D, self.C, self.B, self.A),
            (self.E, self.F, self.G, self.H),
            (self.A, self.B, self.F, self.E),
            (self.B, self.C, self.G, self.F),
            (self.C, self.D, self.H, self.G),
            (self.D, self.A, self.E, self.H)
        ];
    }


    private static double Triple( in ReadOnlyPoint3D a, in ReadOnlyPoint3D b, in ReadOnlyPoint3D c ) => a.Dot(b.Cross(c));
    private static double QuadArea( in ReadOnlyPoint3D p, in ReadOnlyPoint3D q, in ReadOnlyPoint3D r, in ReadOnlyPoint3D s ) => ( r - p ).Cross(s - q).Magnitude() / 2;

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
