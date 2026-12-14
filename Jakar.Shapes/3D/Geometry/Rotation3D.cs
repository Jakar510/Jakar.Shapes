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
    [Pure] public ReadOnlyPoint3D Apply( in ReadOnlyPoint3D point ) => IsZero ? point : ToMatrix().Apply(point);

    /// <summary> Rotates <paramref name="point"/> about <paramref name="origin"/>. </summary>
    [Pure] public ReadOnlyPoint3D Apply( in ReadOnlyPoint3D point, in ReadOnlyPoint3D origin ) => Apply(point - origin) + origin;

    /// <summary> Undoes <see cref="Apply(in ReadOnlyPoint3D)"/>: the rotation matrix is orthonormal, so its inverse is its transpose. </summary>
    [Pure] public ReadOnlyPoint3D ApplyInverse( in ReadOnlyPoint3D point ) => IsZero ? point : ToMatrix().ApplyInverse(point);


    /// <summary> The rotation as a matrix, R = Rz(yaw) · Ry(pitch) · Rx(roll). Use it to rotate many points with one set of sines and cosines. </summary>
    [Pure] public RotationMatrix3D ToMatrix()
    {
        if ( IsZero ) { return RotationMatrix3D.Identity; }

        ( double sy, double cy ) = Math.SinCos(Yaw.Value);
        ( double sp, double cp ) = Math.SinCos(Pitch.Value);
        ( double sr, double cr ) = Math.SinCos(Roll.Value);

        return new RotationMatrix3D(cy * cp, cy * sp * sr - sy * cr, cy * sp * cr + sy * sr,
                                    sy * cp, sy * sp * sr + cy * cr, sy * sp * cr - cy * sr,
                                    -sp,     cp * sr,                cp * cr);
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
