// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes;


public static class Splines3D
{
    extension<TSpline>( TSpline self )
        where TSpline : struct, ISpline3D<TSpline>
    {
        /// <summary> The average of the points. </summary>
        public ReadOnlyPoint3D Center()
        {
            ReadOnlySpan<ReadOnlyPoint3D> points = self.Points;
            if ( points.IsEmpty ) { return ReadOnlyPoint3D.Invalid; }

            double x = 0, y = 0, z = 0;
            foreach ( ref readonly ReadOnlyPoint3D point in points )
            {
                x += point.X;
                y += point.Y;
                z += point.Z;
            }

            return new ReadOnlyPoint3D(x / points.Length, y / points.Length, z / points.Length);
        }

        /// <summary> Total length of the path; <paramref name="closed"/> adds the segment from the last point back to the first. </summary>
        public double PathLength( bool closed = false )
        {
            ReadOnlySpan<ReadOnlyPoint3D> points = self.Points;
            double                        total  = 0;
            for ( int i = 1; i < points.Length; i++ ) { total += points[i - 1].DistanceTo(points[i]); }

            if ( closed && points.Length > 2 ) { total += points[^1].DistanceTo(points[0]); }

            return total;
        }

        public ReadOnlyBox BoundingBox() => ReadOnlyBox.Create(self.Points);

        public TSpline Abs()
        {
            ReadOnlySpan<ReadOnlyPoint3D> points = self.Points;
            ReadOnlyPoint3D[]             result = new ReadOnlyPoint3D[points.Length];
            for ( int i = 0; i < points.Length; i++ ) { result[i] = points[i].Abs(); }

            return TSpline.Create(result);
        }


        public bool IsFinite()
        {
            foreach ( ref readonly ReadOnlyPoint3D point in self.Points )
            {
                if ( !point.IsFinite() ) { return false; }
            }

            return true;
        }
        public bool IsInfinity()
        {
            foreach ( ref readonly ReadOnlyPoint3D point in self.Points )
            {
                if ( point.IsInfinity() ) { return true; }
            }

            return false;
        }
        public bool IsInteger()
        {
            foreach ( ref readonly ReadOnlyPoint3D point in self.Points )
            {
                if ( !point.IsInteger() ) { return false; }
            }

            return true;
        }
        public bool IsNaN()
        {
            foreach ( ref readonly ReadOnlyPoint3D point in self.Points )
            {
                if ( point.IsNaN() ) { return true; }
            }

            return false;
        }
        public bool IsPositive()
        {
            foreach ( ref readonly ReadOnlyPoint3D point in self.Points )
            {
                if ( !point.IsPositive() ) { return false; }
            }

            return true;
        }

        /// <summary> At least two points, none of them NaN or infinite. </summary>
        public bool IsValid() => self.Length > 1 && !self.IsNaN() && self.IsFinite();
    }
}
