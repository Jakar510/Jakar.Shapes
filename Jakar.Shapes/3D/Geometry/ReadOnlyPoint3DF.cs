// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

using System.Numerics;



namespace Jakar.Shapes;


[DefaultValue(nameof(Zero))]
[JsonModel]
public readonly partial struct ReadOnlyPoint3DF( float x, float y, float z ) : IPoint3D<ReadOnlyPoint3DF>, IMathOperators<ReadOnlyPoint3DF>
{
    public static readonly ReadOnlyPoint3DF Invalid = new(float.NaN, float.NaN, float.NaN);
    public static readonly ReadOnlyPoint3DF Zero    = new(0, 0, 0);
    public static readonly ReadOnlyPoint3DF One     = new(1, 1, 1);

    public readonly float X = x;
    public readonly float Y = y;
    public readonly float Z = z;


    static ref readonly ReadOnlyPoint3DF IShape3D<ReadOnlyPoint3DF>.Zero    => ref Zero;
    static ref readonly ReadOnlyPoint3DF IShape3D<ReadOnlyPoint3DF>.One     => ref One;
    static ref readonly ReadOnlyPoint3DF IShape3D<ReadOnlyPoint3DF>.Invalid => ref Invalid;
    bool IValidator.IsValid => this.IsValid();
    ReadOnlyPoint3D IShapeLocation3D.Location => this;
    double IShapeLocation3D.X => X;
    double IShapeLocation3D.Y => Y;
    double IShapeLocation3D.Z => Z;


    public static implicit operator ReadOnlyPoint3D( ReadOnlyPoint3DF value ) => new(value.X, value.Y, value.Z);
    public static explicit operator ReadOnlyPoint3DF( ReadOnlyPoint3D value ) => new((float)value.X, (float)value.Y, (float)value.Z);
    public static implicit operator ReadOnlyPoint3DF( Vector3 value ) => new(value.X, value.Y, value.Z);
    public static implicit operator Vector3( ReadOnlyPoint3DF value ) => new(value.X, value.Y, value.Z);
    public static implicit operator ReadOnlyPoint3DF( int    value ) => new(value, value, value);
    public static implicit operator ReadOnlyPoint3DF( long   value ) => new(value, value, value);
    public static implicit operator ReadOnlyPoint3DF( float  value ) => new(value, value, value);
    public static explicit operator ReadOnlyPoint3DF( double value ) => new((float)value, (float)value, (float)value);


    [Pure] public static ReadOnlyPoint3DF Create( double x, double y, double z ) => new((float)x, (float)y, (float)z);


    public static ReadOnlyPoint3DF operator -( ReadOnlyPoint3DF value ) => Create(-value.X, -value.Y, -value.Z);


    public int CompareTo( ReadOnlyPoint3DF other )
    {
        int c0 = X.CompareTo(other.X);
        if ( c0 != 0 ) { return c0; }

        int c1 = Y.CompareTo(other.Y);
        if ( c1 != 0 ) { return c1; }

        return Z.CompareTo(other.Z);
    }
    public int CompareTo( object? other )
    {
        if ( other is null ) { return 1; }

        return other is ReadOnlyPoint3DF x
                   ? CompareTo(x)
                   : throw new ExpectedValueTypeException(other, typeof(ReadOnlyPoint3DF));
    }
    public bool   Equals( ReadOnlyPoint3DF other ) => X.Equals(other.X) && Y.Equals(other.Y) && Z.Equals(other.Z);
    public override bool   Equals( object? other ) => other is ReadOnlyPoint3DF x && Equals(x);
    public override int    GetHashCode()           => HashCode.Combine(X, Y, Z);
    public override string ToString()              => ToString(null, null);
    public string ToString( string? format, IFormatProvider? formatProvider ) => IPoint3D<ReadOnlyPoint3DF>.ToString(in this, format);


    public static bool operator ==( ReadOnlyPoint3DF? left, ReadOnlyPoint3DF? right ) => Nullable.Equals(left, right);
    public static bool operator ==( ReadOnlyPoint3DF  left, ReadOnlyPoint3DF  right ) => EqualityComparer<ReadOnlyPoint3DF>.Default.Equals(left, right);
    public static bool operator !=( ReadOnlyPoint3DF? left, ReadOnlyPoint3DF? right ) => !Nullable.Equals(left, right);
    public static bool operator !=( ReadOnlyPoint3DF  left, ReadOnlyPoint3DF  right ) => !EqualityComparer<ReadOnlyPoint3DF>.Default.Equals(left, right);
    public static bool operator >( ReadOnlyPoint3DF  left, ReadOnlyPoint3DF  right ) => Comparer<ReadOnlyPoint3DF>.Default.Compare(left, right) > 0;
    public static bool operator >=( ReadOnlyPoint3DF  left, ReadOnlyPoint3DF  right ) => Comparer<ReadOnlyPoint3DF>.Default.Compare(left, right) >= 0;
    public static bool operator <( ReadOnlyPoint3DF  left, ReadOnlyPoint3DF  right ) => Comparer<ReadOnlyPoint3DF>.Default.Compare(left, right) < 0;
    public static bool operator <=( ReadOnlyPoint3DF  left, ReadOnlyPoint3DF  right ) => Comparer<ReadOnlyPoint3DF>.Default.Compare(left, right) <= 0;

    public static ReadOnlyPoint3DF operator +( ReadOnlyPoint3DF self, ReadOnlyPoint3DF                                 value ) => Create(self.X + value.X, self.Y + value.Y, self.Z + value.Z);
    public static ReadOnlyPoint3DF operator -( ReadOnlyPoint3DF self, ReadOnlyPoint3DF                                 value ) => Create(self.X - value.X, self.Y - value.Y, self.Z - value.Z);
    public static ReadOnlyPoint3DF operator *( ReadOnlyPoint3DF self, ReadOnlyPoint3DF                                 value ) => Create(self.X * value.X, self.Y * value.Y, self.Z * value.Z);
    public static ReadOnlyPoint3DF operator /( ReadOnlyPoint3DF self, ReadOnlyPoint3DF                                 value ) => Create(self.X / value.X, self.Y / value.Y, self.Z / value.Z);
    public static ReadOnlyPoint3DF operator +( ReadOnlyPoint3DF self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.X + value.xOffset, self.Y + value.yOffset, self.Z + value.zOffset);
    public static ReadOnlyPoint3DF operator -( ReadOnlyPoint3DF self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.X - value.xOffset, self.Y - value.yOffset, self.Z - value.zOffset);
    public static ReadOnlyPoint3DF operator *( ReadOnlyPoint3DF self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.X * value.xOffset, self.Y * value.yOffset, self.Z * value.zOffset);
    public static ReadOnlyPoint3DF operator /( ReadOnlyPoint3DF self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.X / value.xOffset, self.Y / value.yOffset, self.Z / value.zOffset);
    public static ReadOnlyPoint3DF operator +( ReadOnlyPoint3DF self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.X + value.xOffset, self.Y + value.yOffset, self.Z + value.zOffset);
    public static ReadOnlyPoint3DF operator -( ReadOnlyPoint3DF self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.X - value.xOffset, self.Y - value.yOffset, self.Z - value.zOffset);
    public static ReadOnlyPoint3DF operator *( ReadOnlyPoint3DF self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.X * value.xOffset, self.Y * value.yOffset, self.Z * value.zOffset);
    public static ReadOnlyPoint3DF operator /( ReadOnlyPoint3DF self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.X / value.xOffset, self.Y / value.yOffset, self.Z / value.zOffset);
    public static ReadOnlyPoint3DF operator +( ReadOnlyPoint3DF self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.X + value.xOffset, self.Y + value.yOffset, self.Z + value.zOffset);
    public static ReadOnlyPoint3DF operator -( ReadOnlyPoint3DF self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.X - value.xOffset, self.Y - value.yOffset, self.Z - value.zOffset);
    public static ReadOnlyPoint3DF operator *( ReadOnlyPoint3DF self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.X * value.xOffset, self.Y * value.yOffset, self.Z * value.zOffset);
    public static ReadOnlyPoint3DF operator /( ReadOnlyPoint3DF self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.X / value.xOffset, self.Y / value.yOffset, self.Z / value.zOffset);
    public static ReadOnlyPoint3DF operator +( ReadOnlyPoint3DF self, int                                              value ) => Create(self.X + value, self.Y + value, self.Z + value);
    public static ReadOnlyPoint3DF operator -( ReadOnlyPoint3DF self, int                                              value ) => Create(self.X - value, self.Y - value, self.Z - value);
    public static ReadOnlyPoint3DF operator *( ReadOnlyPoint3DF self, int                                              value ) => Create(self.X * value, self.Y * value, self.Z * value);
    public static ReadOnlyPoint3DF operator /( ReadOnlyPoint3DF self, int                                              value ) => Create(self.X / value, self.Y / value, self.Z / value);
    public static ReadOnlyPoint3DF operator +( ReadOnlyPoint3DF self, float                                            value ) => Create(self.X + value, self.Y + value, self.Z + value);
    public static ReadOnlyPoint3DF operator -( ReadOnlyPoint3DF self, float                                            value ) => Create(self.X - value, self.Y - value, self.Z - value);
    public static ReadOnlyPoint3DF operator *( ReadOnlyPoint3DF self, float                                            value ) => Create(self.X * value, self.Y * value, self.Z * value);
    public static ReadOnlyPoint3DF operator /( ReadOnlyPoint3DF self, float                                            value ) => Create(self.X / value, self.Y / value, self.Z / value);
    public static ReadOnlyPoint3DF operator +( ReadOnlyPoint3DF self, double                                           value ) => Create(self.X + value, self.Y + value, self.Z + value);
    public static ReadOnlyPoint3DF operator -( ReadOnlyPoint3DF self, double                                           value ) => Create(self.X - value, self.Y - value, self.Z - value);
    public static ReadOnlyPoint3DF operator *( ReadOnlyPoint3DF self, double                                           value ) => Create(self.X * value, self.Y * value, self.Z * value);
    public static ReadOnlyPoint3DF operator /( ReadOnlyPoint3DF self, double                                           value ) => Create(self.X / value, self.Y / value, self.Z / value);
}
