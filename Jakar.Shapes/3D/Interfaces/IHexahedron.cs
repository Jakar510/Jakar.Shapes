// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes.Interfaces;


/// <summary>
/// A six-faced solid given by its eight vertices; the 3D counterpart of <see cref="IQuadrilateral{TSelf}"/>.
/// <para>
/// ABCD is one face (the bottom) in order around it, and EFGH the opposite face, with E joined to A, F to B, G to C
/// and H to D. The faces are ABCD, EFGH, ABFE, BCGF, CDHG and DAEH.
/// </para>
/// <para>
/// As with the quadrilaterals, the specialisations (Cube, Rhombohedron, Parallelepiped, Frustum) are distinguished by
/// name rather than by invariant. Use the matching predicate (IsCube, IsRhombohedron, IsParallelepiped, IsFrustum)
/// when the classification has to hold.
/// </para>
/// </summary>
public interface IHexahedron<TSelf> : IShape3D<TSelf>, IShapeLocation3D
    where TSelf : struct, IHexahedron<TSelf>
{
    ReadOnlyPoint3D A { get; }
    ReadOnlyPoint3D B { get; }
    ReadOnlyPoint3D C { get; }
    ReadOnlyPoint3D D { get; }
    ReadOnlyPoint3D E { get; }
    ReadOnlyPoint3D F { get; }
    ReadOnlyPoint3D G { get; }
    ReadOnlyPoint3D H { get; }


    [Pure] public abstract static TSelf Create( ReadOnlyPoint3D a, ReadOnlyPoint3D b, ReadOnlyPoint3D c, ReadOnlyPoint3D d, ReadOnlyPoint3D e, ReadOnlyPoint3D f, ReadOnlyPoint3D g, ReadOnlyPoint3D h );
}
