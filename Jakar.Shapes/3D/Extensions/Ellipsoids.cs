// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

using static Jakar.Shapes.Shapes3D;



namespace Jakar.Shapes;


public static class Ellipsoids
{
    /// <summary> Exponent of Knud Thomsen's surface-area approximation (relative error at most about 1.06%). </summary>
    private const double THOMSEN_P = 1.6075;


    extension<TEllipsoid>( TEllipsoid self )
        where TEllipsoid : struct, IEllipsoid<TEllipsoid>
    {
        public void Deconstruct( out ReadOnlyPoint3D center, out double radiusX, out double radiusY, out double radiusZ ) => ( center, radiusX, radiusY, radiusZ ) = ( self.Center, self.RadiusX, self.RadiusY, self.RadiusZ );


        public double SemiMajorAxis() => Math.Max(self.RadiusX, Math.Max(self.RadiusY, self.RadiusZ));
        public double SemiMinorAxis() => Math.Min(self.RadiusX, Math.Min(self.RadiusY, self.RadiusZ));
        public double Volume()        => 4.0 / 3.0 * Math.PI * self.RadiusX * self.RadiusY * self.RadiusZ;

        /// <summary> Approximate surface area (Knud Thomsen's formula, within about 1.06%); exact for a sphere. </summary>
        public double SurfaceArea()
        {
            double a = Math.Pow(self.RadiusX, THOMSEN_P);
            double b = Math.Pow(self.RadiusY, THOMSEN_P);
            double c = Math.Pow(self.RadiusZ, THOMSEN_P);
            return 4 * Math.PI * Math.Pow(( a * b + a * c + b * c ) / 3, 1 / THOMSEN_P);
        }

        public ReadOnlyPoint3D Centroid()    => self.Center;
        public ReadOnlyBox     BoundingBox() => new(self.Center.X - self.RadiusX, self.Center.Y - self.RadiusY, self.Center.Z - self.RadiusZ, 2 * self.RadiusX, 2 * self.RadiusY, 2 * self.RadiusZ);
        public bool            IsSphere()    => NearlyEqual(self.RadiusX, self.RadiusY) && NearlyEqual(self.RadiusY, self.RadiusZ);


        /// <summary> The point on the surface at <paramref name="azimuth"/> (about Z, from +X) and <paramref name="polar"/> (down from +Z). </summary>
        [Pure] public ReadOnlyPoint3D PointAt( Radians azimuth, Radians polar )
        {
            ( double sinPolar, double cosPolar ) = Math.SinCos(polar.Value);
            ( double sinAzimuth, double cosAzimuth ) = Math.SinCos(azimuth.Value);
            return new ReadOnlyPoint3D(self.Center.X + self.RadiusX * sinPolar * cosAzimuth, self.Center.Y + self.RadiusY * sinPolar * sinAzimuth, self.Center.Z + self.RadiusZ * cosPolar);
        }

        public bool Contains( in ReadOnlyPoint3D point )
        {
            if ( self.RadiusX <= 0 || self.RadiusY <= 0 || self.RadiusZ <= 0 ) { return false; }

            double x = ( point.X - self.Center.X ) / self.RadiusX;
            double y = ( point.Y - self.Center.Y ) / self.RadiusY;
            double z = ( point.Z - self.Center.Z ) / self.RadiusZ;
            return x * x + y * y + z * z <= 1 + TOLERANCE;
        }


        [Pure] public TEllipsoid Scale( double factor ) => TEllipsoid.Create(self.Center, self.RadiusX * factor, self.RadiusY * factor, self.RadiusZ * factor);
        [Pure] public TEllipsoid Scale( double xFactor, double yFactor, double zFactor ) => TEllipsoid.Create(self.Center, self.RadiusX * xFactor, self.RadiusY * yFactor, self.RadiusZ * zFactor);
        [Pure] public TEllipsoid Grow( double amount ) => TEllipsoid.Create(self.Center, self.RadiusX + amount, self.RadiusY + amount, self.RadiusZ + amount);
        [Pure] public TEllipsoid Translate( double xOffset, double yOffset, double zOffset ) => TEllipsoid.Create(new ReadOnlyPoint3D(self.Center.X + xOffset, self.Center.Y + yOffset, self.Center.Z + zOffset), self.RadiusX, self.RadiusY, self.RadiusZ);
        [Pure] public TEllipsoid MoveTo( in ReadOnlyPoint3D center ) => TEllipsoid.Create(center, self.RadiusX, self.RadiusY, self.RadiusZ);
        [Pure] public TEllipsoid Round() => TEllipsoid.Create(self.Center.Round(), Math.Round(self.RadiusX), Math.Round(self.RadiusY), Math.Round(self.RadiusZ));
        [Pure] public TEllipsoid Floor() => TEllipsoid.Create(self.Center.Floor(), Math.Floor(self.RadiusX), Math.Floor(self.RadiusY), Math.Floor(self.RadiusZ));
        [Pure] public TEllipsoid Abs()   => TEllipsoid.Create(self.Center.Abs(),   Math.Abs(self.RadiusX),   Math.Abs(self.RadiusY),   Math.Abs(self.RadiusZ));


        public bool IsFinite()   => self.Center.IsFinite()   && double.IsFinite(self.RadiusX)   && double.IsFinite(self.RadiusY)   && double.IsFinite(self.RadiusZ);
        public bool IsInfinity() => self.Center.IsInfinity() || double.IsInfinity(self.RadiusX) || double.IsInfinity(self.RadiusY) || double.IsInfinity(self.RadiusZ);
        public bool IsInteger()  => self.Center.IsInteger()  && double.IsInteger(self.RadiusX)  && double.IsInteger(self.RadiusY)  && double.IsInteger(self.RadiusZ);
        public bool IsNaN()      => self.Center.IsNaN()      || double.IsNaN(self.RadiusX)      || double.IsNaN(self.RadiusY)      || double.IsNaN(self.RadiusZ);
        public bool IsNegative() => self.RadiusX < 0 || self.RadiusY < 0 || self.RadiusZ < 0;
        public bool IsPositive() => self.RadiusX > 0 && self.RadiusY > 0 && self.RadiusZ > 0;
        public bool IsZero()     => self.Center.IsZero() && self.RadiusX is 0 && self.RadiusY is 0 && self.RadiusZ is 0;
        public bool IsValid()    => !self.IsNaN() && self.IsFinite() && self.IsPositive();
    }
}
