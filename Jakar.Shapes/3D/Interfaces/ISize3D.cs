// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes.Interfaces;


public interface ISize3D<TSelf> : IShape3D<TSelf>, IShapeSize3D
    where TSelf : struct, ISize3D<TSelf>
{
    [Pure] public abstract static TSelf Create( double width, double height, double depth );
}
