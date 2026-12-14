// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

using static Jakar.Shapes.Shapes3D;



namespace Jakar.Shapes;


public static class Tetrahedrons
{
    extension<TTetrahedron>( TTetrahedron self )
        where TTetrahedron : struct, ITetrahedron<TTetrahedron>
    {
        public void Deconstruct( out ReadOnlyPoint3D a, out ReadOnlyPoint3D b, out ReadOnlyPoint3D c, out ReadOnlyPoint3D d ) => ( a, b, c, d ) = ( self.A, self.B, self.C, self.D );


        public ReadOnlyLine3D Ab() => new(self.A, self.B);
        public ReadOnlyLine3D Ac() => new(self.A, self.C);
        public ReadOnlyLine3D Ad() => new(self.A, self.D);
        public ReadOnlyLine3D Bc() => new(self.B, self.C);
        public ReadOnlyLine3D Bd() => new(self.B, self.D);
        public ReadOnlyLine3D Cd() => new(self.C, self.D);


        public (double AB, double AC, double AD, double BC, double BD, double CD) EdgeLengths() =>
            (self.A.DistanceTo(self.B), self.A.DistanceTo(self.C), self.A.DistanceTo(self.D), self.B.DistanceTo(self.C), self.B.DistanceTo(self.D), self.C.DistanceTo(self.D));

        /// <summary> Area of the face opposite each vertex. </summary>
        public (double A, double B, double C, double D) FaceAreas() => (TriangleArea(self.B, self.C, self.D), TriangleArea(self.A, self.C, self.D), TriangleArea(self.A, self.B, self.D), TriangleArea(self.A, self.B, self.C));

        public double SurfaceArea()
        {
            ( double a, double b, double c, double d ) = self.FaceAreas();
            return a + b + c + d;
        }

        /// <summary> Positive when D lies on the side of triangle ABC that its counter-clockwise normal points to. </summary>
        public double SignedVolume() => SignedVolume(self.A, self.B, self.C, self.D);
        public double Volume()       => Math.Abs(self.SignedVolume());

        public ReadOnlyPoint3D Centroid()    => ( self.A + self.B + self.C + self.D ) / 4;
        public ReadOnlyBox     BoundingBox() => ReadOnlyBox.Create<ReadOnlyPoint3D>(self.A, self.B, self.C, self.D);
        public bool            IsRegular()   => AllNearlyEqual(self.EdgeLengths());


        public bool Contains( in ReadOnlyPoint3D point )
        {
            double total = self.SignedVolume();
            if ( Math.Abs(total) <= TOLERANCE ) { return false; }

            double tolerance = TOLERANCE * Math.Max(1.0, Math.Abs(total));
            return SignedVolume(point,  self.B, self.C, self.D) * Math.Sign(total) >= -tolerance &&
                   SignedVolume(self.A, point,  self.C, self.D) * Math.Sign(total) >= -tolerance &&
                   SignedVolume(self.A, self.B, point,  self.D) * Math.Sign(total) >= -tolerance &&
                   SignedVolume(self.A, self.B, self.C, point)  * Math.Sign(total) >= -tolerance;
        }


        /// <summary> The sphere through all four vertices; <see cref="Sphere.Invalid"/> when they are coplanar. </summary>
        public Sphere CircumscribedSphere()
        {
            ReadOnlyPoint3D a      = self.B - self.A;
            ReadOnlyPoint3D b      = self.C - self.A;
            ReadOnlyPoint3D c      = self.D - self.A;
            double          denom  = 2 * a.Dot(b.Cross(c));
            if ( Math.Abs(denom) <= TOLERANCE ) { return Sphere.Invalid; }

            ReadOnlyPoint3D offset = ( b.Cross(c) * a.Dot(a) + c.Cross(a) * b.Dot(b) + a.Cross(b) * c.Dot(c) ) / denom;
            return new Sphere(self.A + offset, offset.Magnitude());
        }

        /// <summary> The largest sphere inside, touching all four faces; <see cref="Sphere.Invalid"/> when the vertices are coplanar. </summary>
        public Sphere InscribedSphere()
        {
            ( double a, double b, double c, double d ) = self.FaceAreas();
            double total = a + b + c + d;
            double volume = self.Volume();
            if ( volume <= TOLERANCE || total <= 0 ) { return Sphere.Invalid; }

            return new Sphere(( self.A * a + self.B * b + self.C * c + self.D * d ) / total, 3 * volume / total);
        }


        /// <summary> Scales about the centroid. </summary>
        [Pure] public TTetrahedron Scale( double factor )
        {
            ReadOnlyPoint3D o = self.Centroid();
            return TTetrahedron.Create(o + ( self.A - o ) * factor, o + ( self.B - o ) * factor, o + ( self.C - o ) * factor, o + ( self.D - o ) * factor);
        }
        [Pure] public TTetrahedron Translate( double xOffset, double yOffset, double zOffset ) => self + ( xOffset, yOffset, zOffset );
        [Pure] public TTetrahedron Rotate( in Rotation3D rotation ) => self.Rotate(rotation, self.Centroid());
        [Pure] public TTetrahedron Rotate( in Rotation3D rotation, in ReadOnlyPoint3D origin )
        {
            RotationMatrix3D matrix = rotation.ToMatrix();
            return TTetrahedron.Create(matrix.Apply(self.A, origin), matrix.Apply(self.B, origin), matrix.Apply(self.C, origin), matrix.Apply(self.D, origin));
        }
        [Pure] public TTetrahedron Round() => TTetrahedron.Create(self.A.Round(), self.B.Round(), self.C.Round(), self.D.Round());
        [Pure] public TTetrahedron Floor() => TTetrahedron.Create(self.A.Floor(), self.B.Floor(), self.C.Floor(), self.D.Floor());
        [Pure] public TTetrahedron Abs()   => TTetrahedron.Create(self.A.Abs(),   self.B.Abs(),   self.C.Abs(),   self.D.Abs());


        public bool IsFinite()   => self.A.IsFinite()   && self.B.IsFinite()   && self.C.IsFinite()   && self.D.IsFinite();
        public bool IsInfinity() => self.A.IsInfinity() || self.B.IsInfinity() || self.C.IsInfinity() || self.D.IsInfinity();
        public bool IsInteger()  => self.A.IsInteger()  && self.B.IsInteger()  && self.C.IsInteger()  && self.D.IsInteger();
        public bool IsNaN()      => self.A.IsNaN()      || self.B.IsNaN()      || self.C.IsNaN()      || self.D.IsNaN();
        public bool IsNegative() => self.A.IsNegative() && self.B.IsNegative() && self.C.IsNegative() && self.D.IsNegative();
        public bool IsPositive() => self.A.IsPositive() && self.B.IsPositive() && self.C.IsPositive() && self.D.IsPositive();
        public bool IsZero()     => self.A.IsZero()     && self.B.IsZero()     && self.C.IsZero()     && self.D.IsZero();

        /// <summary> Finite, and the four vertices are not coplanar. </summary>
        public bool IsValid() => !self.IsNaN() && self.IsFinite() && self.Volume() > TOLERANCE;
    }


    internal static double SignedVolume( in ReadOnlyPoint3D a, in ReadOnlyPoint3D b, in ReadOnlyPoint3D c, in ReadOnlyPoint3D d ) => ( b - a ).Dot(( c - a ).Cross(d - a)) / 6;
    internal static double TriangleArea( in ReadOnlyPoint3D a, in ReadOnlyPoint3D b, in ReadOnlyPoint3D c ) => ( b - a ).Cross(c - a).Magnitude() / 2;

    private static bool AllNearlyEqual( (double, double, double, double, double, double) values ) =>
        NearlyEqual(values.Item1, values.Item2) && NearlyEqual(values.Item1, values.Item3) && NearlyEqual(values.Item1, values.Item4) && NearlyEqual(values.Item1, values.Item5) && NearlyEqual(values.Item1, values.Item6);
}
