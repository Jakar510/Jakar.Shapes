// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes.Interfaces;


/// <summary>
/// A right prism whose two ends are regular polygons: the 2D <see cref="IRegularPolygon{TSelf}"/> extruded along the Z axis.
/// <see cref="Center"/> is the middle of the solid, so the ends sit at Z ± Height / 2.
/// </summary>
public interface IRegularPrism<TSelf> : IShape3D<TSelf>, IShapeLocation3D
    where TSelf : struct, IRegularPrism<TSelf>
{
    /// <summary> Distance from the axis to any vertex of an end. </summary>
    double Circumradius { get; }

    ReadOnlyPoint3D Center { get; }

    /// <summary> Distance between the two ends. </summary>
    double Height { get; }

    /// <summary> Rotation about the Z axis; zero places the first vertex along +X. </summary>
    Radians Rotation { get; }

    /// <summary> Number of sides of each end. Fixed per implementing type. </summary>
    public abstract static int SideCount { get; }


    [Pure] public abstract static TSelf Create( in ReadOnlyPoint3D center, double circumradius, double height, Radians rotation );
    [Pure] public abstract static TSelf Create( in ReadOnlyPoint3D center, double circumradius, double height );
}
