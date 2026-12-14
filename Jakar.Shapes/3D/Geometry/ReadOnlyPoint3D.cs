// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

using System.Numerics;



namespace Jakar.Shapes;


[DefaultValue(nameof(Zero))]
[JsonModel]
public readonly partial struct ReadOnlyPoint3D( double x, double y, double z ) : IPoint3D<ReadOnlyPoint3D>, IMathOperators<ReadOnlyPoint3D>
{
    public static readonly ReadOnlyPoint3D Invalid = new(double.NaN, double.NaN, double.NaN);
    public static readonly ReadOnlyPoint3D Zero    = new(0, 0, 0);
    public static readonly ReadOnlyPoint3D One     = new(1, 1, 1);

    public readonly double X = x;
    public readonly double Y = y;
    public readonly double Z = z;


    static ref readonly ReadOnlyPoint3D IShape3D<ReadOnlyPoint3D>.Zero    => ref Zero;
    static ref readonly ReadOnlyPoint3D IShape3D<ReadOnlyPoint3D>.One     => ref One;
    static ref readonly ReadOnlyPoint3D IShape3D<ReadOnlyPoint3D>.Invalid => ref Invalid;
    bool IValidator.IsValid => this.IsValid();
    ReadOnlyPoint3D IShapeLocation3D.Location => this;
    double IShapeLocation3D.X => X;
    double IShapeLocation3D.Y => Y;
    double IShapeLocation3D.Z => Z;


    public static implicit operator ReadOnlyPoint3D( ReadOnlyPoint value ) => new(value.X, value.Y, 0);
    public static explicit operator ReadOnlyPoint( ReadOnlyPoint3D value ) => new(value.X, value.Y);
    public static implicit operator ReadOnlyPoint3D( Vector3 value ) => new(value.X, value.Y, value.Z);
    public static explicit operator Vector3( ReadOnlyPoint3D value ) => new((float)value.X, (float)value.Y, (float)value.Z);
    public static implicit operator ReadOnlyPoint3D( int    value ) => new(value, value, value);
    public static implicit operator ReadOnlyPoint3D( long   value ) => new(value, value, value);
    public static implicit operator ReadOnlyPoint3D( float  value ) => new(value, value, value);
    public static implicit operator ReadOnlyPoint3D( double value ) => new(value, value, value);


    [Pure] public static ReadOnlyPoint3D Create( double x, double y, double z ) => new(x, y, z);


    public static ReadOnlyPoint3D operator -( ReadOnlyPoint3D value ) => Create(-value.X, -value.Y, -value.Z);


    public int CompareTo( ReadOnlyPoint3D other )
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

        return other is ReadOnlyPoint3D x
                   ? CompareTo(x)
                   : throw new ExpectedValueTypeException(other, typeof(ReadOnlyPoint3D));
    }
    public bool   Equals( ReadOnlyPoint3D other ) => X.Equals(other.X) && Y.Equals(other.Y) && Z.Equals(other.Z);
    public override bool   Equals( object? other ) => other is ReadOnlyPoint3D x && Equals(x);
    public override int    GetHashCode()           => HashCode.Combine(X, Y, Z);
    public override string ToString()              => ToString(null, null);
    public string ToString( string? format, IFormatProvider? formatProvider ) => IPoint3D<ReadOnlyPoint3D>.ToString(in this, format);


    public static bool operator ==( ReadOnlyPoint3D? left, ReadOnlyPoint3D? right ) => Nullable.Equals(left, right);
    public static bool operator ==( ReadOnlyPoint3D  left, ReadOnlyPoint3D  right ) => EqualityComparer<ReadOnlyPoint3D>.Default.Equals(left, right);
    public static bool operator !=( ReadOnlyPoint3D? left, ReadOnlyPoint3D? right ) => !Nullable.Equals(left, right);
    public static bool operator !=( ReadOnlyPoint3D  left, ReadOnlyPoint3D  right ) => !EqualityComparer<ReadOnlyPoint3D>.Default.Equals(left, right);
    public static bool operator >( ReadOnlyPoint3D  left, ReadOnlyPoint3D  right ) => Comparer<ReadOnlyPoint3D>.Default.Compare(left, right) > 0;
    public static bool operator >=( ReadOnlyPoint3D  left, ReadOnlyPoint3D  right ) => Comparer<ReadOnlyPoint3D>.Default.Compare(left, right) >= 0;
    public static bool operator <( ReadOnlyPoint3D  left, ReadOnlyPoint3D  right ) => Comparer<ReadOnlyPoint3D>.Default.Compare(left, right) < 0;
    public static bool operator <=( ReadOnlyPoint3D  left, ReadOnlyPoint3D  right ) => Comparer<ReadOnlyPoint3D>.Default.Compare(left, right) <= 0;

    public static ReadOnlyPoint3D operator +( ReadOnlyPoint3D self, ReadOnlyPoint3D                                  value ) => Create(self.X + value.X, self.Y + value.Y, self.Z + value.Z);
    public static ReadOnlyPoint3D operator -( ReadOnlyPoint3D self, ReadOnlyPoint3D                                  value ) => Create(self.X - value.X, self.Y - value.Y, self.Z - value.Z);
    public static ReadOnlyPoint3D operator *( ReadOnlyPoint3D self, ReadOnlyPoint3D                                  value ) => Create(self.X * value.X, self.Y * value.Y, self.Z * value.Z);
    public static ReadOnlyPoint3D operator /( ReadOnlyPoint3D self, ReadOnlyPoint3D                                  value ) => Create(self.X / value.X, self.Y / value.Y, self.Z / value.Z);
    public static ReadOnlyPoint3D operator +( ReadOnlyPoint3D self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.X + value.xOffset, self.Y + value.yOffset, self.Z + value.zOffset);
    public static ReadOnlyPoint3D operator -( ReadOnlyPoint3D self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.X - value.xOffset, self.Y - value.yOffset, self.Z - value.zOffset);
    public static ReadOnlyPoint3D operator *( ReadOnlyPoint3D self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.X * value.xOffset, self.Y * value.yOffset, self.Z * value.zOffset);
    public static ReadOnlyPoint3D operator /( ReadOnlyPoint3D self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.X / value.xOffset, self.Y / value.yOffset, self.Z / value.zOffset);
    public static ReadOnlyPoint3D operator +( ReadOnlyPoint3D self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.X + value.xOffset, self.Y + value.yOffset, self.Z + value.zOffset);
    public static ReadOnlyPoint3D operator -( ReadOnlyPoint3D self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.X - value.xOffset, self.Y - value.yOffset, self.Z - value.zOffset);
    public static ReadOnlyPoint3D operator *( ReadOnlyPoint3D self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.X * value.xOffset, self.Y * value.yOffset, self.Z * value.zOffset);
    public static ReadOnlyPoint3D operator /( ReadOnlyPoint3D self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.X / value.xOffset, self.Y / value.yOffset, self.Z / value.zOffset);
    public static ReadOnlyPoint3D operator +( ReadOnlyPoint3D self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.X + value.xOffset, self.Y + value.yOffset, self.Z + value.zOffset);
    public static ReadOnlyPoint3D operator -( ReadOnlyPoint3D self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.X - value.xOffset, self.Y - value.yOffset, self.Z - value.zOffset);
    public static ReadOnlyPoint3D operator *( ReadOnlyPoint3D self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.X * value.xOffset, self.Y * value.yOffset, self.Z * value.zOffset);
    public static ReadOnlyPoint3D operator /( ReadOnlyPoint3D self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.X / value.xOffset, self.Y / value.yOffset, self.Z / value.zOffset);
    public static ReadOnlyPoint3D operator +( ReadOnlyPoint3D self, int                                              value ) => Create(self.X + value, self.Y + value, self.Z + value);
    public static ReadOnlyPoint3D operator -( ReadOnlyPoint3D self, int                                              value ) => Create(self.X - value, self.Y - value, self.Z - value);
    public static ReadOnlyPoint3D operator *( ReadOnlyPoint3D self, int                                              value ) => Create(self.X * value, self.Y * value, self.Z * value);
    public static ReadOnlyPoint3D operator /( ReadOnlyPoint3D self, int                                              value ) => Create(self.X / value, self.Y / value, self.Z / value);
    public static ReadOnlyPoint3D operator +( ReadOnlyPoint3D self, float                                            value ) => Create(self.X + value, self.Y + value, self.Z + value);
    public static ReadOnlyPoint3D operator -( ReadOnlyPoint3D self, float                                            value ) => Create(self.X - value, self.Y - value, self.Z - value);
    public static ReadOnlyPoint3D operator *( ReadOnlyPoint3D self, float                                            value ) => Create(self.X * value, self.Y * value, self.Z * value);
    public static ReadOnlyPoint3D operator /( ReadOnlyPoint3D self, float                                            value ) => Create(self.X / value, self.Y / value, self.Z / value);
    public static ReadOnlyPoint3D operator +( ReadOnlyPoint3D self, double                                           value ) => Create(self.X + value, self.Y + value, self.Z + value);
    public static ReadOnlyPoint3D operator -( ReadOnlyPoint3D self, double                                           value ) => Create(self.X - value, self.Y - value, self.Z - value);
    public static ReadOnlyPoint3D operator *( ReadOnlyPoint3D self, double                                           value ) => Create(self.X * value, self.Y * value, self.Z * value);
    public static ReadOnlyPoint3D operator /( ReadOnlyPoint3D self, double                                           value ) => Create(self.X / value, self.Y / value, self.Z / value);
}
