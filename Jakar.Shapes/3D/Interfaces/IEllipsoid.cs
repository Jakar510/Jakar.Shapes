// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes.Interfaces;


/// <summary> An axis-aligned ellipsoid: one radius per axis. A sphere is the special case where all three are equal. </summary>
public interface IEllipsoid<TSelf> : IShape3D<TSelf>, IShapeLocation3D
    where TSelf : struct, IEllipsoid<TSelf>
{
    ReadOnlyPoint3D Center  { get; }
    double          RadiusX { get; }
    double          RadiusY { get; }
    double          RadiusZ { get; }


    [Pure] public abstract static TSelf Create( in ReadOnlyPoint3D center, double radiusX, double radiusY, double radiusZ );
}
