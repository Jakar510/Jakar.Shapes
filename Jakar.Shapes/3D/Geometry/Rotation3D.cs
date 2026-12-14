// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes;


/// <summary>
/// An orientation in space as yaw (about Z), pitch (about Y) and roll (about X), applied roll first, then pitch, then yaw.
/// The 3D counterpart of the single <see cref="Radians"/> rotation that 2D shapes carry.
/// </summary>
[DefaultValue(nameof(Zero))]
[JsonModel]
public readonly partial struct Rotation3D( Radians yaw, Radians pitch, Radians roll ) : IFormattable, IEquatable<Rotation3D>, IComparable<Rotation3D>
{
    public static readonly Rotation3D Zero = new(Radians.Zero, Radians.Zero, Radians.Zero);

    public readonly Radians Yaw   = yaw;
    public readonly Radians Pitch = pitch;
    public readonly Radians Roll  = roll;


    [JsonMember(Ignore = true)] public bool IsZero => Yaw.Value == 0 && Pitch.Value == 0 && Roll.Value == 0;


    /// <summary> A rotation about the Z axis only, matching how 2D shapes rotate. </summary>
    [Pure] public static Rotation3D AboutZ( Radians angle ) => new(angle, Radians.Zero, Radians.Zero);


    /// <summary> Rotates <paramref name="point"/> about the origin. </summary>
    [Pure] public ReadOnlyPoint3D Apply( in ReadOnlyPoint3D point )
    {
        if ( IsZero ) { return point; }

        Matrix(out double m00, out double m01, out double m02, out double m10, out double m11, out double m12, out double m20, out double m21, out double m22);

        return new ReadOnlyPoint3D(m00 * point.X + m01 * point.Y + m02 * point.Z,
                                   m10 * point.X + m11 * point.Y + m12 * point.Z,
                                   m20 * point.X + m21 * point.Y + m22 * point.Z);
    }

    /// <summary> Rotates <paramref name="point"/> about <paramref name="origin"/>. </summary>
    [Pure] public ReadOnlyPoint3D Apply( in ReadOnlyPoint3D point, in ReadOnlyPoint3D origin ) => Apply(point - origin) + origin;

    /// <summary> Undoes <see cref="Apply(in ReadOnlyPoint3D)"/>: the rotation matrix is orthonormal, so its inverse is its transpose. </summary>
    [Pure] public ReadOnlyPoint3D ApplyInverse( in ReadOnlyPoint3D point )
    {
        if ( IsZero ) { return point; }

        Matrix(out double m00, out double m01, out double m02, out double m10, out double m11, out double m12, out double m20, out double m21, out double m22);

        return new ReadOnlyPoint3D(m00 * point.X + m10 * point.Y + m20 * point.Z,
                                   m01 * point.X + m11 * point.Y + m21 * point.Z,
                                   m02 * point.X + m12 * point.Y + m22 * point.Z);
    }


    // R = Rz(yaw) * Ry(pitch) * Rx(roll)
    private void Matrix( out double m00, out double m01, out double m02, out double m10, out double m11, out double m12, out double m20, out double m21, out double m22 )
    {
        ( double sy, double cy ) = Math.SinCos(Yaw.Value);
        ( double sp, double cp ) = Math.SinCos(Pitch.Value);
        ( double sr, double cr ) = Math.SinCos(Roll.Value);

        m00 = cy * cp;
        m01 = cy * sp * sr - sy * cr;
        m02 = cy * sp * cr + sy * sr;
        m10 = sy * cp;
        m11 = sy * sp * sr + cy * cr;
        m12 = sy * sp * cr - cy * sr;
        m20 = -sp;
        m21 = cp * sr;
        m22 = cp * cr;
    }


    public int CompareTo( Rotation3D other )
    {
        int yaw = Yaw.Value.CompareTo(other.Yaw.Value);
        if ( yaw != 0 ) { return yaw; }

        int pitch = Pitch.Value.CompareTo(other.Pitch.Value);
        return pitch != 0
                   ? pitch
                   : Roll.Value.CompareTo(other.Roll.Value);
    }
    public          bool   Equals( Rotation3D other ) => Yaw.Value.Equals(other.Yaw.Value) && Pitch.Value.Equals(other.Pitch.Value) && Roll.Value.Equals(other.Roll.Value);
    public override bool   Equals( object?    other ) => other is Rotation3D x && Equals(x);
    public override int    GetHashCode()              => HashCode.Combine(Yaw.Value, Pitch.Value, Roll.Value);
    public override string ToString()                 => ToString(null, null);
    public string ToString( string? format, IFormatProvider? formatProvider ) => Shapes3D.Describe(this, format, $"{nameof(Rotation3D)}<{nameof(Yaw)}: {Yaw}, {nameof(Pitch)}: {Pitch}, {nameof(Roll)}: {Roll}>");


    public static bool operator ==( Rotation3D left, Rotation3D right ) => left.Equals(right);
    public static bool operator !=( Rotation3D left, Rotation3D right ) => !left.Equals(right);
}
