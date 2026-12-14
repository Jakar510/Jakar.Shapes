// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes.Interfaces;


public interface ISphere<TSelf> : IShape3D<TSelf>, IShapeLocation3D
    where TSelf : struct, ISphere<TSelf>, IJsonSerializable<TSelf>
{
    ReadOnlyPoint3D Center { get; }
    double          Radius { get; }


    [Pure] public abstract static TSelf Create( in ReadOnlyPoint3D center, double radius );
}
