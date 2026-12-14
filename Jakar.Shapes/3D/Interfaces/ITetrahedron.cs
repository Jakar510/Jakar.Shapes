// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes.Interfaces;


/// <summary> A solid with four triangular faces, given by its four vertices; the 3D counterpart of <see cref="ITriangle{TSelf}"/>. </summary>
public interface ITetrahedron<TSelf> : IShape3D<TSelf>, IShapeLocation3D
    where TSelf : struct, ITetrahedron<TSelf>
{
    ReadOnlyPoint3D A { get; }
    ReadOnlyPoint3D B { get; }
    ReadOnlyPoint3D C { get; }
    ReadOnlyPoint3D D { get; }


    [Pure] public abstract static TSelf Create( in ReadOnlyPoint3D a, in ReadOnlyPoint3D b, in ReadOnlyPoint3D c, in ReadOnlyPoint3D d );
}
