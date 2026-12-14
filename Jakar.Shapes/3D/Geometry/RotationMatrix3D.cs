// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes;


/// <summary>
/// A <see cref="Rotation3D"/> worked out once as a 3×3 matrix. <see cref="Rotation3D.Apply(in ReadOnlyPoint3D)"/> recomputes three
/// sines and cosines on every call; take a matrix with <see cref="Rotation3D.ToMatrix"/> when rotating more than one point.
/// </summary>
public readonly struct RotationMatrix3D
{
    public static readonly RotationMatrix3D Identity = new(1, 0, 0, 0, 1, 0, 0, 0, 1);

    public readonly double M00, M01, M02, M10, M11, M12, M20, M21, M22;


    public RotationMatrix3D( double m00, double m01, double m02, double m10, double m11, double m12, double m20, double m21, double m22 )
    {
        M00 = m00; M01 = m01; M02 = m02;
        M10 = m10; M11 = m11; M12 = m12;
        M20 = m20; M21 = m21; M22 = m22;
    }


    /// <summary> Rotates <paramref name="point"/> about the origin. </summary>
    [Pure] public ReadOnlyPoint3D Apply( in ReadOnlyPoint3D point ) =>
        new(M00 * point.X + M01 * point.Y + M02 * point.Z,
            M10 * point.X + M11 * point.Y + M12 * point.Z,
            M20 * point.X + M21 * point.Y + M22 * point.Z);

    /// <summary> Rotates <paramref name="point"/> about <paramref name="origin"/>. </summary>
    [Pure] public ReadOnlyPoint3D Apply( in ReadOnlyPoint3D point, in ReadOnlyPoint3D origin ) => Apply(point - origin) + origin;

    /// <summary> Undoes <see cref="Apply(in ReadOnlyPoint3D)"/>: the matrix is orthonormal, so its inverse is its transpose. </summary>
    [Pure] public ReadOnlyPoint3D ApplyInverse( in ReadOnlyPoint3D point ) =>
        new(M00 * point.X + M10 * point.Y + M20 * point.Z,
            M01 * point.X + M11 * point.Y + M21 * point.Z,
            M02 * point.X + M12 * point.Y + M22 * point.Z);
}
