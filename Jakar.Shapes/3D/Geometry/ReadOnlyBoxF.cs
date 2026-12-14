// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes;


/// <summary> An axis-aligned box (cuboid), the 3D counterpart of a rectangle. (X, Y, Z) is the minimum corner. </summary>
[DefaultValue(nameof(Zero))]
[JsonModel]
public readonly partial struct ReadOnlyBoxF( float x, float y, float z, float width, float height, float depth ) : IBox<ReadOnlyBoxF>, IMathOperators<ReadOnlyBoxF>
{
    public static readonly ReadOnlyBoxF Invalid = new(float.NaN, float.NaN, float.NaN, float.NaN, float.NaN, float.NaN);
    public static readonly ReadOnlyBoxF Zero    = new(0, 0, 0, 0, 0, 0);
    public static readonly ReadOnlyBoxF One     = new(0, 0, 0, 1, 1, 1);

    public readonly float X      = x;
    public readonly float Y      = y;
    public readonly float Z      = z;
    public readonly float Width  = width;
    public readonly float Height = height;
    public readonly float Depth  = depth;


    static ref readonly ReadOnlyBoxF IShape3D<ReadOnlyBoxF>.Zero    => ref Zero;
    static ref readonly ReadOnlyBoxF IShape3D<ReadOnlyBoxF>.One     => ref One;
    static ref readonly ReadOnlyBoxF IShape3D<ReadOnlyBoxF>.Invalid => ref Invalid;
    bool IValidator.IsValid => this.IsValid();
    double IShapeLocation3D.X      => X;
    double IShapeLocation3D.Y      => Y;
    double IShapeLocation3D.Z      => Z;
    double IShapeSize3D.Width  => Width;
    double IShapeSize3D.Height => Height;
    double IShapeSize3D.Depth  => Depth;
    [JsonMember(Ignore = true)] public ReadOnlyPoint3D Location => new(X, Y, Z);
    [JsonMember(Ignore = true)] public ReadOnlySize3D  Size     => new(Width, Height, Depth);


    public static implicit operator ReadOnlyBoxF( int    value ) => new(0, 0, 0, value, value, value);
    public static implicit operator ReadOnlyBoxF( long   value ) => new(0, 0, 0, value, value, value);
    public static implicit operator ReadOnlyBoxF( float  value ) => new(0, 0, 0, value, value, value);
    public static explicit operator ReadOnlyBoxF( double value ) => new(0, 0, 0, (float)value, (float)value, (float)value);
    public static implicit operator ReadOnlyBox( ReadOnlyBoxF value ) => new(value.X, value.Y, value.Z, value.Width, value.Height, value.Depth);
    public static explicit operator ReadOnlyBoxF( ReadOnlyBox value ) => new((float)value.X, (float)value.Y, (float)value.Z, (float)value.Width, (float)value.Height, (float)value.Depth);


    [Pure] public static ReadOnlyBoxF Create( double x, double y, double z, double width, double height, double depth ) => new((float)x, (float)y, (float)z, (float)width, (float)height, (float)depth);
    [Pure] public static ReadOnlyBoxF Create( in ReadOnlyPoint3D location, in ReadOnlySize3D size ) => Create(location.X, location.Y, location.Z, size.Width, size.Height, size.Depth);

    /// <summary> The box spanning two opposite corners, in either order. </summary>
    [Pure] public static ReadOnlyBoxF FromCorners( in ReadOnlyPoint3D first, in ReadOnlyPoint3D second )
    {
        double x = Math.Min(first.X, second.X);
        double y = Math.Min(first.Y, second.Y);
        double z = Math.Min(first.Z, second.Z);
        return Create(x, y, z, Math.Max(first.X, second.X) - x, Math.Max(first.Y, second.Y) - y, Math.Max(first.Z, second.Z) - z);
    }

    /// <summary> The smallest box holding every point; <see cref="Zero"/> when there are none. </summary>
    [Pure] public static ReadOnlyBoxF Create<TPoint>( params ReadOnlySpan<TPoint> points )
        where TPoint : struct, IPoint3D<TPoint>
    {
        if ( points.IsEmpty ) { return Zero; }

        double minX = double.PositiveInfinity, minY = double.PositiveInfinity, minZ = double.PositiveInfinity;
        double maxX = double.NegativeInfinity, maxY = double.NegativeInfinity, maxZ = double.NegativeInfinity;

        foreach ( ref readonly TPoint point in points )
        {
            minX = Math.Min(minX, point.X);
            minY = Math.Min(minY, point.Y);
            minZ = Math.Min(minZ, point.Z);
            maxX = Math.Max(maxX, point.X);
            maxY = Math.Max(maxY, point.Y);
            maxZ = Math.Max(maxZ, point.Z);
        }

        return Create(minX, minY, minZ, maxX - minX, maxY - minY, maxZ - minZ);
    }


    public int CompareTo( ReadOnlyBoxF other )
    {
        int c0 = X.CompareTo(other.X);
        if ( c0 != 0 ) { return c0; }

        int c1 = Y.CompareTo(other.Y);
        if ( c1 != 0 ) { return c1; }

        int c2 = Z.CompareTo(other.Z);
        if ( c2 != 0 ) { return c2; }

        int c3 = Width.CompareTo(other.Width);
        if ( c3 != 0 ) { return c3; }

        int c4 = Height.CompareTo(other.Height);
        if ( c4 != 0 ) { return c4; }

        return Depth.CompareTo(other.Depth);
    }
    public int CompareTo( object? other )
    {
        if ( other is null ) { return 1; }

        return other is ReadOnlyBoxF x
                   ? CompareTo(x)
                   : throw new ExpectedValueTypeException(other, typeof(ReadOnlyBoxF));
    }
    public bool   Equals( ReadOnlyBoxF other ) => X.Equals(other.X) && Y.Equals(other.Y) && Z.Equals(other.Z) && Width.Equals(other.Width) && Height.Equals(other.Height) && Depth.Equals(other.Depth);
    public override bool   Equals( object? other ) => other is ReadOnlyBoxF x && Equals(x);
    public override int    GetHashCode()           => HashCode.Combine(X, Y, Z, Width, Height, Depth);
    public override string ToString()              => ToString(null, null);
    public string ToString( string? format, IFormatProvider? formatProvider ) => IBox<ReadOnlyBoxF>.ToString(in this, format);


    public static bool operator ==( ReadOnlyBoxF? left, ReadOnlyBoxF? right ) => Nullable.Equals(left, right);
    public static bool operator ==( ReadOnlyBoxF  left, ReadOnlyBoxF  right ) => EqualityComparer<ReadOnlyBoxF>.Default.Equals(left, right);
    public static bool operator !=( ReadOnlyBoxF? left, ReadOnlyBoxF? right ) => !Nullable.Equals(left, right);
    public static bool operator !=( ReadOnlyBoxF  left, ReadOnlyBoxF  right ) => !EqualityComparer<ReadOnlyBoxF>.Default.Equals(left, right);
    public static bool operator >( ReadOnlyBoxF  left, ReadOnlyBoxF  right ) => Comparer<ReadOnlyBoxF>.Default.Compare(left, right) > 0;
    public static bool operator >=( ReadOnlyBoxF  left, ReadOnlyBoxF  right ) => Comparer<ReadOnlyBoxF>.Default.Compare(left, right) >= 0;
    public static bool operator <( ReadOnlyBoxF  left, ReadOnlyBoxF  right ) => Comparer<ReadOnlyBoxF>.Default.Compare(left, right) < 0;
    public static bool operator <=( ReadOnlyBoxF  left, ReadOnlyBoxF  right ) => Comparer<ReadOnlyBoxF>.Default.Compare(left, right) <= 0;

    public static ReadOnlyBoxF operator +( ReadOnlyBoxF self, ReadOnlyBoxF                                     value ) => Create(self.X + value.X, self.Y + value.Y, self.Z + value.Z, self.Width + value.Width, self.Height + value.Height, self.Depth + value.Depth);
    public static ReadOnlyBoxF operator -( ReadOnlyBoxF self, ReadOnlyBoxF                                     value ) => Create(self.X - value.X, self.Y - value.Y, self.Z - value.Z, self.Width - value.Width, self.Height - value.Height, self.Depth - value.Depth);
    public static ReadOnlyBoxF operator *( ReadOnlyBoxF self, ReadOnlyBoxF                                     value ) => Create(self.X * value.X, self.Y * value.Y, self.Z * value.Z, self.Width * value.Width, self.Height * value.Height, self.Depth * value.Depth);
    public static ReadOnlyBoxF operator /( ReadOnlyBoxF self, ReadOnlyBoxF                                     value ) => Create(self.X / value.X, self.Y / value.Y, self.Z / value.Z, self.Width / value.Width, self.Height / value.Height, self.Depth / value.Depth);
    public static ReadOnlyBoxF operator +( ReadOnlyBoxF self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.X, self.Y, self.Z, self.Width + value.xOffset, self.Height + value.yOffset, self.Depth + value.zOffset);
    public static ReadOnlyBoxF operator -( ReadOnlyBoxF self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.X, self.Y, self.Z, self.Width - value.xOffset, self.Height - value.yOffset, self.Depth - value.zOffset);
    public static ReadOnlyBoxF operator *( ReadOnlyBoxF self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.X, self.Y, self.Z, self.Width * value.xOffset, self.Height * value.yOffset, self.Depth * value.zOffset);
    public static ReadOnlyBoxF operator /( ReadOnlyBoxF self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.X, self.Y, self.Z, self.Width / value.xOffset, self.Height / value.yOffset, self.Depth / value.zOffset);
    public static ReadOnlyBoxF operator +( ReadOnlyBoxF self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.X, self.Y, self.Z, self.Width + value.xOffset, self.Height + value.yOffset, self.Depth + value.zOffset);
    public static ReadOnlyBoxF operator -( ReadOnlyBoxF self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.X, self.Y, self.Z, self.Width - value.xOffset, self.Height - value.yOffset, self.Depth - value.zOffset);
    public static ReadOnlyBoxF operator *( ReadOnlyBoxF self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.X, self.Y, self.Z, self.Width * value.xOffset, self.Height * value.yOffset, self.Depth * value.zOffset);
    public static ReadOnlyBoxF operator /( ReadOnlyBoxF self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.X, self.Y, self.Z, self.Width / value.xOffset, self.Height / value.yOffset, self.Depth / value.zOffset);
    public static ReadOnlyBoxF operator +( ReadOnlyBoxF self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.X, self.Y, self.Z, self.Width + value.xOffset, self.Height + value.yOffset, self.Depth + value.zOffset);
    public static ReadOnlyBoxF operator -( ReadOnlyBoxF self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.X, self.Y, self.Z, self.Width - value.xOffset, self.Height - value.yOffset, self.Depth - value.zOffset);
    public static ReadOnlyBoxF operator *( ReadOnlyBoxF self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.X, self.Y, self.Z, self.Width * value.xOffset, self.Height * value.yOffset, self.Depth * value.zOffset);
    public static ReadOnlyBoxF operator /( ReadOnlyBoxF self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.X, self.Y, self.Z, self.Width / value.xOffset, self.Height / value.yOffset, self.Depth / value.zOffset);
    public static ReadOnlyBoxF operator +( ReadOnlyBoxF self, int                                              value ) => Create(self.X, self.Y, self.Z, self.Width + value, self.Height + value, self.Depth + value);
    public static ReadOnlyBoxF operator -( ReadOnlyBoxF self, int                                              value ) => Create(self.X, self.Y, self.Z, self.Width - value, self.Height - value, self.Depth - value);
    public static ReadOnlyBoxF operator *( ReadOnlyBoxF self, int                                              value ) => Create(self.X, self.Y, self.Z, self.Width * value, self.Height * value, self.Depth * value);
    public static ReadOnlyBoxF operator /( ReadOnlyBoxF self, int                                              value ) => Create(self.X, self.Y, self.Z, self.Width / value, self.Height / value, self.Depth / value);
    public static ReadOnlyBoxF operator +( ReadOnlyBoxF self, float                                            value ) => Create(self.X, self.Y, self.Z, self.Width + value, self.Height + value, self.Depth + value);
    public static ReadOnlyBoxF operator -( ReadOnlyBoxF self, float                                            value ) => Create(self.X, self.Y, self.Z, self.Width - value, self.Height - value, self.Depth - value);
    public static ReadOnlyBoxF operator *( ReadOnlyBoxF self, float                                            value ) => Create(self.X, self.Y, self.Z, self.Width * value, self.Height * value, self.Depth * value);
    public static ReadOnlyBoxF operator /( ReadOnlyBoxF self, float                                            value ) => Create(self.X, self.Y, self.Z, self.Width / value, self.Height / value, self.Depth / value);
    public static ReadOnlyBoxF operator +( ReadOnlyBoxF self, double                                           value ) => Create(self.X, self.Y, self.Z, self.Width + value, self.Height + value, self.Depth + value);
    public static ReadOnlyBoxF operator -( ReadOnlyBoxF self, double                                           value ) => Create(self.X, self.Y, self.Z, self.Width - value, self.Height - value, self.Depth - value);
    public static ReadOnlyBoxF operator *( ReadOnlyBoxF self, double                                           value ) => Create(self.X, self.Y, self.Z, self.Width * value, self.Height * value, self.Depth * value);
    public static ReadOnlyBoxF operator /( ReadOnlyBoxF self, double                                           value ) => Create(self.X, self.Y, self.Z, self.Width / value, self.Height / value, self.Depth / value);
}
