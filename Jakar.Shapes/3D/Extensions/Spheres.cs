// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

using static Jakar.Shapes.Shapes3D;



namespace Jakar.Shapes;


public static class Spheres
{
    extension<TSphere>( TSphere self )
        where TSphere : struct, ISphere<TSphere>
    {
        public void Deconstruct( out ReadOnlyPoint3D center, out double radius ) => ( center, radius ) = ( self.Center, self.Radius );


        public double          Diameter()    => 2 * self.Radius;
        public double          Volume()      => 4.0 / 3.0 * Math.PI * self.Radius * self.Radius * self.Radius;
        public double          SurfaceArea() => 4 * Math.PI * self.Radius * self.Radius;
        public ReadOnlyPoint3D Centroid()    => self.Center;
        public ReadOnlyBox     BoundingBox() => new(self.Center.X - self.Radius, self.Center.Y - self.Radius, self.Center.Z - self.Radius, 2 * self.Radius, 2 * self.Radius, 2 * self.Radius);


        /// <summary> The point on the surface at <paramref name="azimuth"/> (about Z, from +X) and <paramref name="polar"/> (down from +Z). </summary>
        [Pure] public ReadOnlyPoint3D PointAt( Radians azimuth, Radians polar )
        {
            ( double sinPolar, double cosPolar ) = Math.SinCos(polar.Value);
            ( double sinAzimuth, double cosAzimuth ) = Math.SinCos(azimuth.Value);
            return new ReadOnlyPoint3D(self.Center.X + self.Radius * sinPolar * cosAzimuth, self.Center.Y + self.Radius * sinPolar * sinAzimuth, self.Center.Z + self.Radius * cosPolar);
        }


        public bool Contains( in ReadOnlyPoint3D point ) => self.Center.DistanceTo(point) <= self.Radius + TOLERANCE;

        /// <summary> Distance from the surface to <paramref name="point"/>: positive outside, negative inside. </summary>
        public double DistanceTo( in ReadOnlyPoint3D point ) => self.Center.DistanceTo(point) - self.Radius;

        public bool Intersects<TOther>( in TOther other )
            where TOther : struct, ISphere<TOther> => self.Center.DistanceTo(other.Center) <= self.Radius + other.Radius + TOLERANCE;

        public bool Encloses<TOther>( in TOther other )
            where TOther : struct, ISphere<TOther> => self.Center.DistanceTo(other.Center) + other.Radius <= self.Radius + TOLERANCE;

        public bool Intersects( in ReadOnlyBox box )
        {
            double x = Math.Clamp(self.Center.X, box.X, box.X + box.Width);
            double y = Math.Clamp(self.Center.Y, box.Y, box.Y + box.Height);
            double z = Math.Clamp(self.Center.Z, box.Z, box.Z + box.Depth);
            return self.Center.DistanceTo(new ReadOnlyPoint3D(x, y, z)) <= self.Radius + TOLERANCE;
        }


        /// <summary> Secant when the line passes through the interior, tangent when it only touches the surface, otherwise disjoint. </summary>
        public SphereLineRelation GetLineRelation<TLine>( in TLine line )
            where TLine : struct, ILine3D<TLine>
        {
            double distance = line.DistanceTo(self.Center);
            if ( Math.Abs(distance - self.Radius) <= TOLERANCE * Math.Max(1.0, self.Radius) ) { return SphereLineRelation.Tangent; }

            return distance < self.Radius
                       ? SphereLineRelation.Secant
                       : SphereLineRelation.Disjoint;
        }
        public bool IsTangent<TLine>( in TLine line )
            where TLine : struct, ILine3D<TLine> => self.GetLineRelation(in line) is SphereLineRelation.Tangent;
        public bool IsSecant<TLine>( in TLine line )
            where TLine : struct, ILine3D<TLine> => self.GetLineRelation(in line) is SphereLineRelation.Secant;
        public bool IsDisjoint<TLine>( in TLine line )
            where TLine : struct, ILine3D<TLine> => self.GetLineRelation(in line) is SphereLineRelation.Disjoint;


        [Pure] public TSphere Scale( double factor ) => TSphere.Create(self.Center, self.Radius * factor);
        [Pure] public TSphere Grow( double  amount ) => TSphere.Create(self.Center, self.Radius + amount);
        [Pure] public TSphere Translate( double xOffset, double yOffset, double zOffset ) => TSphere.Create(new ReadOnlyPoint3D(self.Center.X + xOffset, self.Center.Y + yOffset, self.Center.Z + zOffset), self.Radius);
        [Pure] public TSphere MoveTo( in ReadOnlyPoint3D center ) => TSphere.Create(center, self.Radius);

        /// <summary> Rotates the centre about <paramref name="origin"/>; a sphere looks the same however it is turned about its own centre. </summary>
        [Pure] public TSphere Rotate( Rotation3D rotation, in ReadOnlyPoint3D origin ) => TSphere.Create(rotation.Apply(self.Center, origin), self.Radius);

        [Pure] public TSphere Round() => TSphere.Create(self.Center.Round(), Math.Round(self.Radius));
        [Pure] public TSphere Floor() => TSphere.Create(self.Center.Floor(), Math.Floor(self.Radius));
        [Pure] public TSphere Abs()   => TSphere.Create(self.Center.Abs(),   Math.Abs(self.Radius));


        public bool IsFinite()   => self.Center.IsFinite()   && double.IsFinite(self.Radius);
        public bool IsInfinity() => self.Center.IsInfinity() || double.IsInfinity(self.Radius);
        public bool IsInteger()  => self.Center.IsInteger()  && double.IsInteger(self.Radius);
        public bool IsNaN()      => self.Center.IsNaN()      || double.IsNaN(self.Radius);
        public bool IsNegative() => self.Radius < 0;
        public bool IsPositive() => self.Radius > 0;
        public bool IsZero()     => self.Center.IsZero() && self.Radius is 0;
        public bool IsValid()    => !self.IsNaN() && self.IsFinite() && self.Radius > 0;
    }
}
