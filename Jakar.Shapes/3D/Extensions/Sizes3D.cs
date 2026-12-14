// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes;


public static class Sizes3D
{
    extension<TSize>( TSize self )
        where TSize : struct, ISize3D<TSize>
    {
        [Pure] public TSize Round() => TSize.Create(self.Width.Round(), self.Height.Round(), self.Depth.Round());
        [Pure] public TSize Floor() => TSize.Create(self.Width.Floor(), self.Height.Floor(), self.Depth.Floor());
        [Pure] public TSize Abs()   => TSize.Create(double.Abs(self.Width), double.Abs(self.Height), double.Abs(self.Depth));


        public void Deconstruct( out double width, out double height, out double depth )
        {
            width  = self.Width;
            height = self.Height;
            depth  = self.Depth;
        }


        public double Volume()       => self.Width * self.Height * self.Depth;
        public double SurfaceArea()  => 2 * ( self.Width * self.Height + self.Height * self.Depth + self.Width * self.Depth );
        public double DiagonalLength() => Math.Sqrt(self.Width * self.Width + self.Height * self.Height + self.Depth * self.Depth);
        public bool   IsAtLeast<TOther>( in TOther other )
            where TOther : struct, ISize3D<TOther> => other.Width <= self.Width && other.Height <= self.Height && other.Depth <= self.Depth;


        public bool IsFinite()   => double.IsFinite(self.Width)   && double.IsFinite(self.Height)   && double.IsFinite(self.Depth);
        public bool IsInfinity() => double.IsInfinity(self.Width) || double.IsInfinity(self.Height) || double.IsInfinity(self.Depth);
        public bool IsInteger()  => double.IsInteger(self.Width)  && double.IsInteger(self.Height)  && double.IsInteger(self.Depth);
        public bool IsNaN()      => double.IsNaN(self.Width)      || double.IsNaN(self.Height)      || double.IsNaN(self.Depth);
        public bool IsValid()    => !self.IsNaN() && self.IsFinite();
        public bool IsNegative() => self.Width < 0 || self.Height < 0 || self.Depth < 0;
        public bool IsPositive() => self is { Width: > 0, Height: > 0, Depth: > 0 };
        public bool IsZero()     => self is { Width: 0, Height: 0, Depth: 0 };


        public TSize Add<TOther>( TOther value )
            where TOther : struct, ISize3D<TOther> => TSize.Create(self.Width + value.Width, self.Height + value.Height, self.Depth + value.Depth);
        public TSize Subtract<TOther>( TOther value )
            where TOther : struct, ISize3D<TOther> => TSize.Create(self.Width - value.Width, self.Height - value.Height, self.Depth - value.Depth);
        public TSize Multiply<TOther>( TOther value )
            where TOther : struct, ISize3D<TOther> => TSize.Create(self.Width * value.Width, self.Height * value.Height, self.Depth * value.Depth);
        public TSize Divide<TOther>( TOther value )
            where TOther : struct, ISize3D<TOther> => TSize.Create(self.Width / value.Width, self.Height / value.Height, self.Depth / value.Depth);
    }
}
