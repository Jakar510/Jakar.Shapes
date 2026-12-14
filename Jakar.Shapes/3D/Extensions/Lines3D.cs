// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes;


public static class Lines3D
{
    extension<TLine>( TLine self )
        where TLine : struct, ILine3D<TLine>
    {
        public void Deconstruct( out ReadOnlyPoint3D start, out ReadOnlyPoint3D end ) => ( start, end ) = ( self.Start, self.End );
        public void Deconstruct( out ReadOnlyPoint3D start, out ReadOnlyPoint3D end, out bool isFinite ) => ( start, end, isFinite ) = ( self.Start, self.End, self.IsFinite );


        [Pure] public TLine Round()   => TLine.Create(self.Start.Round(), self.End.Round(), self.IsFinite);
        [Pure] public TLine Floor()   => TLine.Create(self.Start.Floor(), self.End.Floor(), self.IsFinite);
        [Pure] public TLine Abs()     => TLine.Create(self.Start.Abs(),   self.End.Abs(),   self.IsFinite);
        [Pure] public TLine Reverse() => TLine.Create(self.End,           self.Start,       self.IsFinite);


        public ReadOnlyPoint3D Center()    => self.Start.Lerp(self.End, 0.5);
        public ReadOnlyPoint3D Direction() => self.End - self.Start;

        /// <summary> The point a fraction <paramref name="t"/> of the way from Start (0) to End (1). </summary>
        public ReadOnlyPoint3D PointAt( double t ) => self.Start.Lerp(self.End, t);

        /// <summary> The point on the line nearest <paramref name="point"/>; clamped to the segment when the line is finite. </summary>
        public ReadOnlyPoint3D ClosestPoint( in ReadOnlyPoint3D point )
        {
            ReadOnlyPoint3D direction = self.Direction();
            double          lengthSq  = direction.Dot(direction);
            if ( lengthSq == 0 ) { return self.Start; }

            double t = ( point - self.Start ).Dot(direction) / lengthSq;
            if ( self.IsFinite ) { t = Math.Clamp(t, 0, 1); }

            return self.PointAt(t);
        }

        public double DistanceTo( in ReadOnlyPoint3D point ) => self.ClosestPoint(in point).DistanceTo(point);


        public bool IsNaN()      => self.Start.IsNaN()      || self.End.IsNaN();
        public bool IsInfinity() => self.Start.IsInfinity() || self.End.IsInfinity();
        public bool IsInteger()  => self.Start.IsInteger()  && self.End.IsInteger();
        public bool IsValid()    => self.Start.IsValid()    && self.End.IsValid();
        public bool IsNegative() => self.Start.IsNegative() && self.End.IsNegative();
        public bool IsPositive() => self.Start.IsPositive() && self.End.IsPositive();
        public bool IsZero()     => self.Start.IsZero()     && self.End.IsZero();


        [Pure] public TLine WithStart( in ReadOnlyPoint3D start ) => TLine.Create(start,      self.End, self.IsFinite);
        [Pure] public TLine WithEnd( in ReadOnlyPoint3D   end )   => TLine.Create(self.Start, end,      self.IsFinite);
    }
}
