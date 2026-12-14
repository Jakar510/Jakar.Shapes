// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes;


public static class Thicknesses3D
{
    extension<TThickness>( TThickness self )
        where TThickness : struct, IThickness3D<TThickness>
    {
        public bool IsNaN()    => double.IsNaN(self.Left) || double.IsNaN(self.Top) || double.IsNaN(self.Right) || double.IsNaN(self.Bottom) || double.IsNaN(self.Front) || double.IsNaN(self.Back);
        public bool IsFinite() => double.IsFinite(self.Left) && double.IsFinite(self.Top) && double.IsFinite(self.Right) && double.IsFinite(self.Bottom) && double.IsFinite(self.Front) && double.IsFinite(self.Back);
        public bool IsValid()  => !self.IsNaN() && self.IsFinite();
    }
}
