// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes.Interfaces;


public interface ILine3D<TSelf> : IShape3D<TSelf>
    where TSelf : struct, ILine3D<TSelf>, IJsonSerializable<TSelf>
{
    ReadOnlyPoint3D End      { get; }
    bool            IsFinite { get; }
    double          Length   { get; }
    ReadOnlyPoint3D Start    { get; }


    [Pure] public abstract static TSelf Create( in ReadOnlyPoint3D start, in ReadOnlyPoint3D end, bool isFinite = true );
}
