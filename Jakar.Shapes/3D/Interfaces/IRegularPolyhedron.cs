// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes.Interfaces;


/// <summary>
/// A Platonic solid described by its centre, circumradius (centre to vertex) and rotation; the 3D counterpart of
/// <see cref="IRegularPolygon{TSelf}"/>. The face, vertex and edge counts are fixed per type.
/// </summary>
public interface IRegularPolyhedron<TSelf> : IShape3D<TSelf>, IShapeLocation3D
    where TSelf : struct, IRegularPolyhedron<TSelf>
{
    /// <summary> Distance from the centre to any vertex. </summary>
    double Circumradius { get; }

    ReadOnlyPoint3D Center { get; }

    /// <summary> Rotation applied about the centre. </summary>
    Rotation3D Rotation { get; }

    public abstract static int EdgeCount   { get; }
    public abstract static int FaceCount   { get; }
    public abstract static int VertexCount { get; }

    /// <summary> The vertices of the unrotated solid with circumradius 1, centred on the origin. </summary>
    public abstract static ReadOnlySpan<ReadOnlyPoint3D> UnitVertices { get; }


    [Pure] public abstract static TSelf Create( in ReadOnlyPoint3D center, double circumradius, in Rotation3D rotation );
    [Pure] public abstract static TSelf Create( in ReadOnlyPoint3D center, double circumradius );
}
