// Jakar.Extensions :: Jakar.Shapes
// 09/29/2025  10:07

using ZLinq;



namespace Jakar.Shapes;


public static class Splines
{
    extension<TSpline>( TSpline self )
        where TSpline : struct, ISpline<TSpline>
    {
        public ReadOnlyPoint Center()
        {
            ReadOnlySpan<ReadOnlyPoint> points = self.Points;
            double                      x      = 0;
            double                      y      = 0;

            foreach ( ref readonly ReadOnlyPoint point in points ) // one pass instead of one per axis
            {
                x += point.X;
                y += point.Y;
            }

            return new ReadOnlyPoint(x / self.Length, y / self.Length);
        }

        public TSpline Abs() => TSpline.Create(self.AsValueEnumerable()
                                                   .Select(static x => x.Abs())
                                                   .ToArray());

        public bool IsFinite()
        {
            foreach ( ref readonly ReadOnlyPoint point in self.Points )
            {
                if ( !point.IsFinite() ) { return false; }
            }

            return true;
        }
        public bool IsInfinity()
        {
            foreach ( ref readonly ReadOnlyPoint point in self.Points )
            {
                if ( point.IsInfinity() ) { return true; }
            }

            return false;
        }
        public bool IsInteger()
        {
            foreach ( ref readonly ReadOnlyPoint point in self.Points )
            {
                if ( !point.IsInteger() ) { return false; }
            }

            return true;
        }
        public bool IsNaN()
        {
            foreach ( ref readonly ReadOnlyPoint point in self.Points )
            {
                if ( point.IsNaN() ) { return true; }
            }

            return false;
        }
        public bool IsNegative()
        {
            foreach ( ref readonly ReadOnlyPoint point in self.Points )
            {
                if ( point.IsNegative() ) { return true; }
            }

            return false;
        }
        public bool IsValid()
        {
            foreach ( ref readonly ReadOnlyPoint point in self.Points )
            {
                if ( !point.IsValid() ) { return false; }
            }

            return true;
        }
        /// <summary> Every point is positive, as for the other shapes (this used to answer "any point is NaN"). </summary>
        public bool IsPositive()
        {
            foreach ( ref readonly ReadOnlyPoint point in self.Points )
            {
                if ( !point.IsPositive() ) { return false; }
            }

            return true;
        }
        public bool IsZero()
        {
            foreach ( ref readonly ReadOnlyPoint point in self.Points )
            {
                if ( point.IsZero() ) { return true; }
            }

            return false;
        }
    }
}
