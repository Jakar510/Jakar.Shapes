// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes;


public static class Points3D
{
    extension<TPoint>( TPoint self )
        where TPoint : struct, IPoint3D<TPoint>
    {
        [Pure] public TPoint Round() => TPoint.Create(self.X.Round(), self.Y.Round(), self.Z.Round());
        [Pure] public TPoint Floor() => TPoint.Create(self.X.Floor(), self.Y.Floor(), self.Z.Floor());
        [Pure] public TPoint Abs()   => TPoint.Create(double.Abs(self.X), double.Abs(self.Y), double.Abs(self.Z));


        public void Deconstruct( out float x, out float y, out float z )
        {
            x = (float)self.X;
            y = (float)self.Y;
            z = (float)self.Z;
        }
        public void Deconstruct( out double x, out double y, out double z )
        {
            x = self.X;
            y = self.Y;
            z = self.Z;
        }


        public bool IsFinite()   => double.IsFinite(self.X)   && double.IsFinite(self.Y)   && double.IsFinite(self.Z);
        public bool IsInfinity() => double.IsInfinity(self.X) || double.IsInfinity(self.Y) || double.IsInfinity(self.Z);
        public bool IsInteger()  => double.IsInteger(self.X)  && double.IsInteger(self.Y)  && double.IsInteger(self.Z);
        public bool IsNaN()      => double.IsNaN(self.X)      || double.IsNaN(self.Y)      || double.IsNaN(self.Z);
        public bool IsValid()    => !self.IsNaN() && self.IsFinite();
        public bool IsNegative() => self is { X: < 0, Y: < 0, Z: < 0 };
        public bool IsPositive() => self is { X: > 0, Y: > 0, Z: > 0 };
        public bool IsZero()     => self is { X: 0, Y: 0, Z: 0 };


        /// <summary> Which side of each axis the point lies on: Right/Left for X, Top/Bottom for Y, Front/Back for Z. </summary>
        public Octant GetOctant()
        {
            Octant result = global::Jakar.Shapes.Octant.None;
            if ( self.X > 0 ) { result |= global::Jakar.Shapes.Octant.Right; }
            else if ( self.X < 0 ) { result |= global::Jakar.Shapes.Octant.Left; }

            if ( self.Y > 0 ) { result |= global::Jakar.Shapes.Octant.Top; }
            else if ( self.Y < 0 ) { result |= global::Jakar.Shapes.Octant.Bottom; }

            if ( self.Z > 0 ) { result |= global::Jakar.Shapes.Octant.Front; }
            else if ( self.Z < 0 ) { result |= global::Jakar.Shapes.Octant.Back; }

            return result;
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)] public double DistanceTo<TOther>( TOther other )
            where TOther : struct, IPoint3D<TOther>
        {
            double x = self.X - other.X;
            double y = self.Y - other.Y;
            double z = self.Z - other.Z;
            return Math.Sqrt(x * x + y * y + z * z);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)] public double DistanceSquaredTo<TOther>( TOther other )
            where TOther : struct, IPoint3D<TOther>
        {
            double x = self.X - other.X;
            double y = self.Y - other.Y;
            double z = self.Z - other.Z;
            return x * x + y * y + z * z;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)] public double Dot( TPoint   other ) => self.X * other.X + self.Y * other.Y + self.Z * other.Z;
        [MethodImpl(MethodImplOptions.AggressiveInlining)] public TPoint Cross( TPoint other ) => TPoint.Create(self.Y * other.Z - self.Z * other.Y, self.Z * other.X - self.X * other.Z, self.X * other.Y - self.Y * other.X);
        [MethodImpl(MethodImplOptions.AggressiveInlining)] public double Magnitude()           => Math.Sqrt(self.X * self.X + self.Y * self.Y + self.Z * self.Z);

        /// <summary> The unit vector in the same direction; the point itself when it is the origin. </summary>
        public TPoint Normalize()
        {
            double magnitude = self.Magnitude();
            return magnitude == 0
                       ? self
                       : TPoint.Create(self.X / magnitude, self.Y / magnitude, self.Z / magnitude);
        }

        /// <summary> The point a fraction <paramref name="t"/> of the way from this point to <paramref name="other"/>. </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)] public TPoint Lerp( TPoint other, double t ) => TPoint.Create(self.X + ( other.X - self.X ) * t, self.Y + ( other.Y - self.Y ) * t, self.Z + ( other.Z - self.Z ) * t);

        /// <summary> The angle at this point between the rays to <paramref name="p1"/> and <paramref name="p2"/>, in radians. </summary>
        public double AngleBetween( TPoint p1, TPoint p2 )
        {
            TPoint v1   = self.Subtract(p1);
            TPoint v2   = self.Subtract(p2);
            double mag1 = v1.Magnitude();
            double mag2 = v2.Magnitude();
            if ( mag1 == 0 || mag2 == 0 ) { return 0; }

            return Math.Acos(Math.Clamp(v1.Dot(v2) / ( mag1 * mag2 ), -1.0, 1.0));
        }


        public TPoint Add<TOther>( TOther value )
            where TOther : struct, IPoint3D<TOther> => TPoint.Create(self.X + value.X, self.Y + value.Y, self.Z + value.Z);
        public TPoint Subtract<TOther>( TOther value )
            where TOther : struct, IPoint3D<TOther> => TPoint.Create(self.X - value.X, self.Y - value.Y, self.Z - value.Z);
        public TPoint Multiply<TOther>( TOther value )
            where TOther : struct, IPoint3D<TOther> => TPoint.Create(self.X * value.X, self.Y * value.Y, self.Z * value.Z);
        public TPoint Divide<TOther>( TOther value )
            where TOther : struct, IPoint3D<TOther> => TPoint.Create(self.X / value.X, self.Y / value.Y, self.Z / value.Z);


        public TPoint Add( (double xOffset, double yOffset, double zOffset)      value ) => TPoint.Create(self.X + value.xOffset, self.Y + value.yOffset, self.Z + value.zOffset);
        public TPoint Subtract( (double xOffset, double yOffset, double zOffset) value ) => TPoint.Create(self.X - value.xOffset, self.Y - value.yOffset, self.Z - value.zOffset);
        public TPoint Multiply( (double xOffset, double yOffset, double zOffset) value ) => TPoint.Create(self.X * value.xOffset, self.Y * value.yOffset, self.Z * value.zOffset);
        public TPoint Divide( (double xOffset, double yOffset, double zOffset)   value ) => TPoint.Create(self.X / value.xOffset, self.Y / value.yOffset, self.Z / value.zOffset);
        public TPoint Add( double                                                value ) => TPoint.Create(self.X + value, self.Y + value, self.Z + value);
        public TPoint Subtract( double                                           value ) => TPoint.Create(self.X - value, self.Y - value, self.Z - value);
        public TPoint Multiply( double                                           value ) => TPoint.Create(self.X * value, self.Y * value, self.Z * value);
        public TPoint Divide( double                                             value ) => TPoint.Create(self.X / value, self.Y / value, self.Z / value);
    }
}
