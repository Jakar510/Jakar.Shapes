// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes;


public static class Boxes
{
    extension<TBox>( TBox self )
        where TBox : struct, IBox<TBox>
    {
        [Pure] public double MaxX() => self.X + self.Width;
        [Pure] public double MaxY() => self.Y + self.Height;
        [Pure] public double MaxZ() => self.Z + self.Depth;

        /// <summary> The corner with the smallest X, Y and Z. </summary>
        [Pure] public ReadOnlyPoint3D Min() => new(self.X, self.Y, self.Z);

        /// <summary> The corner with the largest X, Y and Z. </summary>
        [Pure] public ReadOnlyPoint3D Max()      => new(self.MaxX(), self.MaxY(), self.MaxZ());
        [Pure] public ReadOnlyPoint3D Center()   => new(self.X + self.Width / 2, self.Y + self.Height / 2, self.Z + self.Depth / 2);
        [Pure] public ReadOnlyPoint3D Centroid() => self.Center();


        /// <summary> Writes the eight corners into <paramref name="destination"/>: the Z = min face first (counter-clockwise from the minimum corner), then the Z = max face. </summary>
        public ReadOnlySpan<ReadOnlyPoint3D> Corners( Span<ReadOnlyPoint3D> destination )
        {
            if ( destination.Length < 8 ) { throw new ArgumentException("A box has 8 corners.", nameof(destination)); }

            double x0 = self.X, y0 = self.Y, z0 = self.Z, x1 = self.MaxX(), y1 = self.MaxY(), z1 = self.MaxZ();
            destination[0] = new ReadOnlyPoint3D(x0, y0, z0);
            destination[1] = new ReadOnlyPoint3D(x1, y0, z0);
            destination[2] = new ReadOnlyPoint3D(x1, y1, z0);
            destination[3] = new ReadOnlyPoint3D(x0, y1, z0);
            destination[4] = new ReadOnlyPoint3D(x0, y0, z1);
            destination[5] = new ReadOnlyPoint3D(x1, y0, z1);
            destination[6] = new ReadOnlyPoint3D(x1, y1, z1);
            destination[7] = new ReadOnlyPoint3D(x0, y1, z1);
            return destination[..8];
        }

        /// <summary> The box as a <see cref="Parallelepiped"/>, with its corners in <see cref="IHexahedron{TSelf}"/> order. </summary>
        [Pure] public Parallelepiped ToParallelepiped()
        {
            Span<ReadOnlyPoint3D> c = stackalloc ReadOnlyPoint3D[8];
            self.Corners(c);
            return new Parallelepiped(c[0], c[1], c[2], c[3], c[4], c[5], c[6], c[7]);
        }


        public double Volume()         => self.Width * self.Height * self.Depth;
        public double SurfaceArea()    => 2 * ( self.Width * self.Height + self.Height * self.Depth + self.Width * self.Depth );
        public double DiagonalLength() => Math.Sqrt(self.Width * self.Width + self.Height * self.Height + self.Depth * self.Depth);
        public TBox   BoundingBox()    => self;


        public bool Contains<TPoint>( in TPoint point )
            where TPoint : struct, IPoint3D<TPoint> => point.X >= self.X && point.X <= self.MaxX() && point.Y >= self.Y && point.Y <= self.MaxY() && point.Z >= self.Z && point.Z <= self.MaxZ();

        /// <summary> Whether <paramref name="other"/> lies wholly inside this box. </summary>
        public bool Encloses<TOther>( in TOther other )
            where TOther : struct, IBox<TOther> => other.X >= self.X && other.Y >= self.Y && other.Z >= self.Z && other.X + other.Width <= self.MaxX() && other.Y + other.Height <= self.MaxY() && other.Z + other.Depth <= self.MaxZ();

        public bool ContainsAll<TPoint>( params ReadOnlySpan<TPoint> points )
            where TPoint : struct, IPoint3D<TPoint>
        {
            foreach ( ref readonly TPoint point in points )
            {
                if ( !self.Contains(in point) ) { return false; }
            }

            return true;
        }
        public bool ContainsAny<TPoint>( params ReadOnlySpan<TPoint> points )
            where TPoint : struct, IPoint3D<TPoint>
        {
            foreach ( ref readonly TPoint point in points )
            {
                if ( self.Contains(in point) ) { return true; }
            }

            return false;
        }

        /// <summary> Whether the two boxes overlap or touch. </summary>
        public bool IntersectsWith<TOther>( in TOther other )
            where TOther : struct, IBox<TOther> => self.X <= other.X + other.Width && other.X <= self.MaxX() && self.Y <= other.Y + other.Height && other.Y <= self.MaxY() && self.Z <= other.Z + other.Depth && other.Z <= self.MaxZ();

        /// <summary> The smallest box holding both. </summary>
        [Pure] public TBox Union<TOther>( in TOther other )
            where TOther : struct, IBox<TOther>
        {
            double x = Math.Min(self.X, other.X);
            double y = Math.Min(self.Y, other.Y);
            double z = Math.Min(self.Z, other.Z);
            return TBox.Create(x, y, z, Math.Max(self.MaxX(), other.X + other.Width) - x, Math.Max(self.MaxY(), other.Y + other.Height) - y, Math.Max(self.MaxZ(), other.Z + other.Depth) - z);
        }

        /// <summary> The overlap of the two boxes; <c>Zero</c> when they do not intersect. </summary>
        [Pure] public TBox Intersection<TOther>( in TOther other )
            where TOther : struct, IBox<TOther>
        {
            if ( !self.IntersectsWith(in other) ) { return TBox.Zero; }

            double x = Math.Max(self.X, other.X);
            double y = Math.Max(self.Y, other.Y);
            double z = Math.Max(self.Z, other.Z);
            return TBox.Create(x, y, z, Math.Min(self.MaxX(), other.X + other.Width) - x, Math.Min(self.MaxY(), other.Y + other.Height) - y, Math.Min(self.MaxZ(), other.Z + other.Depth) - z);
        }

        /// <summary> Shrinks the box by <paramref name="padding"/> on each side. </summary>
        [Pure] public TBox Pad( in ReadOnlyThickness3D padding ) => TBox.Create(self.X + padding.Left, self.Y + padding.Top, self.Z + padding.Front, self.Width - padding.HorizontalThickness, self.Height - padding.VerticalThickness, self.Depth - padding.DepthThickness);


        /// <summary> Scales the box about its centre. </summary>
        [Pure] public TBox Scale( double factor )
        {
            double width  = self.Width  * factor;
            double height = self.Height * factor;
            double depth  = self.Depth  * factor;
            ReadOnlyPoint3D center = self.Center();
            return TBox.Create(center.X - width / 2, center.Y - height / 2, center.Z - depth / 2, width, height, depth);
        }

        /// <summary> Moves every face outward by <paramref name="amount"/>. </summary>
        [Pure] public TBox Grow( double amount ) => TBox.Create(self.X - amount, self.Y - amount, self.Z - amount, self.Width + 2 * amount, self.Height + 2 * amount, self.Depth + 2 * amount);
        [Pure] public TBox Translate( double xOffset, double yOffset, double zOffset ) => TBox.Create(self.X + xOffset, self.Y + yOffset, self.Z + zOffset, self.Width, self.Height, self.Depth);
        [Pure] public TBox MoveTo( in ReadOnlyPoint3D location ) => TBox.Create(location.X, location.Y, location.Z, self.Width, self.Height, self.Depth);
        [Pure] public TBox Round() => TBox.Create(self.X.Round(), self.Y.Round(), self.Z.Round(), self.Width.Round(), self.Height.Round(), self.Depth.Round());
        [Pure] public TBox Floor() => TBox.Create(self.X.Floor(), self.Y.Floor(), self.Z.Floor(), self.Width.Floor(), self.Height.Floor(), self.Depth.Floor());
        [Pure] public TBox Abs()   => TBox.Create(double.Abs(self.X), double.Abs(self.Y), double.Abs(self.Z), double.Abs(self.Width), double.Abs(self.Height), double.Abs(self.Depth));


        public void Deconstruct( out double x, out double y, out double z, out double width, out double height, out double depth ) => ( x, y, z, width, height, depth ) = ( self.X, self.Y, self.Z, self.Width, self.Height, self.Depth );
        public void Deconstruct( out ReadOnlyPoint3D location, out ReadOnlySize3D size ) => ( location, size ) = ( new ReadOnlyPoint3D(self.X, self.Y, self.Z), new ReadOnlySize3D(self.Width, self.Height, self.Depth) );


        public bool IsFinite()   => double.IsFinite(self.X) && double.IsFinite(self.Y) && double.IsFinite(self.Z) && double.IsFinite(self.Width) && double.IsFinite(self.Height) && double.IsFinite(self.Depth);
        public bool IsInfinity() => double.IsInfinity(self.X) || double.IsInfinity(self.Y) || double.IsInfinity(self.Z) || double.IsInfinity(self.Width) || double.IsInfinity(self.Height) || double.IsInfinity(self.Depth);
        public bool IsInteger()  => double.IsInteger(self.X) && double.IsInteger(self.Y) && double.IsInteger(self.Z) && double.IsInteger(self.Width) && double.IsInteger(self.Height) && double.IsInteger(self.Depth);
        public bool IsNaN()      => double.IsNaN(self.X) || double.IsNaN(self.Y) || double.IsNaN(self.Z) || double.IsNaN(self.Width) || double.IsNaN(self.Height) || double.IsNaN(self.Depth);
        public bool IsValid()    => !self.IsNaN() && self.IsFinite() && self.IsPositive();
        public bool IsPositive() => self is { Width: > 0, Height: > 0, Depth: > 0 };
        public bool IsNegative() => self.Width < 0 || self.Height < 0 || self.Depth < 0;
        public bool IsZero()     => self.Width == 0 || self.Height == 0 || self.Depth == 0;
    }
}
