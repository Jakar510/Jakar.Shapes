// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes;


/// <summary> An axis-aligned box whose position and dimensions can be changed in place. (X, Y, Z) is the minimum corner. </summary>
[DefaultValue(nameof(Zero))]
[JsonModel]
public partial struct MutableBox( double x, double y, double z, double width, double height, double depth ) : IBox<MutableBox>, IMathOperators<MutableBox>
{
    public static readonly MutableBox Invalid = new(double.NaN, double.NaN, double.NaN, double.NaN, double.NaN, double.NaN);
    public static readonly MutableBox Zero    = new(0, 0, 0, 0, 0, 0);
    public static readonly MutableBox One     = new(0, 0, 0, 1, 1, 1);

    public double X      { get; set; } = x;
    public double Y      { get; set; } = y;
    public double Z      { get; set; } = z;
    public double Width  { get; set; } = width;
    public double Height { get; set; } = height;
    public double Depth  { get; set; } = depth;


    static ref readonly MutableBox IShape3D<MutableBox>.Zero    => ref Zero;
    static ref readonly MutableBox IShape3D<MutableBox>.One     => ref One;
    static ref readonly MutableBox IShape3D<MutableBox>.Invalid => ref Invalid;
    bool IValidator.IsValid => this.IsValid();

    [JsonMember(Ignore = true)] public ReadOnlyPoint3D Location
    {
        readonly get => new(X, Y, Z);
        set
        {
            X = value.X;
            Y = value.Y;
            Z = value.Z;
        }
    }

    [JsonMember(Ignore = true)] public ReadOnlySize3D Size
    {
        readonly get => new(Width, Height, Depth);
        set
        {
            Width  = value.Width;
            Height = value.Height;
            Depth  = value.Depth;
        }
    }


    public static implicit operator ReadOnlyBox( MutableBox value ) => new(value.X, value.Y, value.Z, value.Width, value.Height, value.Depth);
    public static implicit operator MutableBox( ReadOnlyBox value ) => new(value.X, value.Y, value.Z, value.Width, value.Height, value.Depth);
    public static implicit operator MutableBox( ReadOnlyBoxF value ) => new(value.X, value.Y, value.Z, value.Width, value.Height, value.Depth);
    public static implicit operator MutableBox( int    value ) => new(0, 0, 0, value, value, value);
    public static implicit operator MutableBox( long   value ) => new(0, 0, 0, value, value, value);
    public static implicit operator MutableBox( float  value ) => new(0, 0, 0, value, value, value);
    public static implicit operator MutableBox( double value ) => new(0, 0, 0, value, value, value);


    [Pure] public static MutableBox Create( double x, double y, double z, double width, double height, double depth ) => new(x, y, z, width, height, depth);
    [Pure] public static MutableBox Create( in ReadOnlyPoint3D location, in ReadOnlySize3D size ) => Create(location.X, location.Y, location.Z, size.Width, size.Height, size.Depth);

    /// <summary> The box spanning two opposite corners, in either order. </summary>
    [Pure] public static MutableBox FromCorners( in ReadOnlyPoint3D first, in ReadOnlyPoint3D second )
    {
        double x = Math.Min(first.X, second.X);
        double y = Math.Min(first.Y, second.Y);
        double z = Math.Min(first.Z, second.Z);
        return Create(x, y, z, Math.Max(first.X, second.X) - x, Math.Max(first.Y, second.Y) - y, Math.Max(first.Z, second.Z) - z);
    }

    /// <summary> The smallest box holding every point; <see cref="Zero"/> when there are none. </summary>
    [Pure] public static MutableBox Create<TPoint>( params ReadOnlySpan<TPoint> points )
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


    public readonly int CompareTo( MutableBox other )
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
    public readonly int CompareTo( object? other )
    {
        if ( other is null ) { return 1; }

        return other is MutableBox x
                   ? CompareTo(x)
                   : throw new ExpectedValueTypeException(other, typeof(MutableBox));
    }
    public readonly bool   Equals( MutableBox other ) => X.Equals(other.X) && Y.Equals(other.Y) && Z.Equals(other.Z) && Width.Equals(other.Width) && Height.Equals(other.Height) && Depth.Equals(other.Depth);
    public override bool   Equals( object? other ) => other is MutableBox x && Equals(x);
    public override int    GetHashCode()           => HashCode.Combine(X, Y, Z, Width, Height, Depth);
    public override string ToString()              => ToString(null, null);
    public readonly string ToString( string? format, IFormatProvider? formatProvider ) => IBox<MutableBox>.ToString(in this, format);


    public static bool operator ==( MutableBox? left, MutableBox? right ) => Nullable.Equals(left, right);
    public static bool operator ==( MutableBox  left, MutableBox  right ) => EqualityComparer<MutableBox>.Default.Equals(left, right);
    public static bool operator !=( MutableBox? left, MutableBox? right ) => !Nullable.Equals(left, right);
    public static bool operator !=( MutableBox  left, MutableBox  right ) => !EqualityComparer<MutableBox>.Default.Equals(left, right);
    public static bool operator >( MutableBox  left, MutableBox  right ) => Comparer<MutableBox>.Default.Compare(left, right) > 0;
    public static bool operator >=( MutableBox  left, MutableBox  right ) => Comparer<MutableBox>.Default.Compare(left, right) >= 0;
    public static bool operator <( MutableBox  left, MutableBox  right ) => Comparer<MutableBox>.Default.Compare(left, right) < 0;
    public static bool operator <=( MutableBox  left, MutableBox  right ) => Comparer<MutableBox>.Default.Compare(left, right) <= 0;

    public static MutableBox operator +( MutableBox self, MutableBox                                       value ) => Create(self.X + value.X, self.Y + value.Y, self.Z + value.Z, self.Width + value.Width, self.Height + value.Height, self.Depth + value.Depth);
    public static MutableBox operator -( MutableBox self, MutableBox                                       value ) => Create(self.X - value.X, self.Y - value.Y, self.Z - value.Z, self.Width - value.Width, self.Height - value.Height, self.Depth - value.Depth);
    public static MutableBox operator *( MutableBox self, MutableBox                                       value ) => Create(self.X * value.X, self.Y * value.Y, self.Z * value.Z, self.Width * value.Width, self.Height * value.Height, self.Depth * value.Depth);
    public static MutableBox operator /( MutableBox self, MutableBox                                       value ) => Create(self.X / value.X, self.Y / value.Y, self.Z / value.Z, self.Width / value.Width, self.Height / value.Height, self.Depth / value.Depth);
    public static MutableBox operator +( MutableBox self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.X, self.Y, self.Z, self.Width + value.xOffset, self.Height + value.yOffset, self.Depth + value.zOffset);
    public static MutableBox operator -( MutableBox self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.X, self.Y, self.Z, self.Width - value.xOffset, self.Height - value.yOffset, self.Depth - value.zOffset);
    public static MutableBox operator *( MutableBox self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.X, self.Y, self.Z, self.Width * value.xOffset, self.Height * value.yOffset, self.Depth * value.zOffset);
    public static MutableBox operator /( MutableBox self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.X, self.Y, self.Z, self.Width / value.xOffset, self.Height / value.yOffset, self.Depth / value.zOffset);
    public static MutableBox operator +( MutableBox self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.X, self.Y, self.Z, self.Width + value.xOffset, self.Height + value.yOffset, self.Depth + value.zOffset);
    public static MutableBox operator -( MutableBox self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.X, self.Y, self.Z, self.Width - value.xOffset, self.Height - value.yOffset, self.Depth - value.zOffset);
    public static MutableBox operator *( MutableBox self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.X, self.Y, self.Z, self.Width * value.xOffset, self.Height * value.yOffset, self.Depth * value.zOffset);
    public static MutableBox operator /( MutableBox self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.X, self.Y, self.Z, self.Width / value.xOffset, self.Height / value.yOffset, self.Depth / value.zOffset);
    public static MutableBox operator +( MutableBox self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.X, self.Y, self.Z, self.Width + value.xOffset, self.Height + value.yOffset, self.Depth + value.zOffset);
    public static MutableBox operator -( MutableBox self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.X, self.Y, self.Z, self.Width - value.xOffset, self.Height - value.yOffset, self.Depth - value.zOffset);
    public static MutableBox operator *( MutableBox self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.X, self.Y, self.Z, self.Width * value.xOffset, self.Height * value.yOffset, self.Depth * value.zOffset);
    public static MutableBox operator /( MutableBox self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.X, self.Y, self.Z, self.Width / value.xOffset, self.Height / value.yOffset, self.Depth / value.zOffset);
    public static MutableBox operator +( MutableBox self, int                                              value ) => Create(self.X, self.Y, self.Z, self.Width + value, self.Height + value, self.Depth + value);
    public static MutableBox operator -( MutableBox self, int                                              value ) => Create(self.X, self.Y, self.Z, self.Width - value, self.Height - value, self.Depth - value);
    public static MutableBox operator *( MutableBox self, int                                              value ) => Create(self.X, self.Y, self.Z, self.Width * value, self.Height * value, self.Depth * value);
    public static MutableBox operator /( MutableBox self, int                                              value ) => Create(self.X, self.Y, self.Z, self.Width / value, self.Height / value, self.Depth / value);
    public static MutableBox operator +( MutableBox self, float                                            value ) => Create(self.X, self.Y, self.Z, self.Width + value, self.Height + value, self.Depth + value);
    public static MutableBox operator -( MutableBox self, float                                            value ) => Create(self.X, self.Y, self.Z, self.Width - value, self.Height - value, self.Depth - value);
    public static MutableBox operator *( MutableBox self, float                                            value ) => Create(self.X, self.Y, self.Z, self.Width * value, self.Height * value, self.Depth * value);
    public static MutableBox operator /( MutableBox self, float                                            value ) => Create(self.X, self.Y, self.Z, self.Width / value, self.Height / value, self.Depth / value);
    public static MutableBox operator +( MutableBox self, double                                           value ) => Create(self.X, self.Y, self.Z, self.Width + value, self.Height + value, self.Depth + value);
    public static MutableBox operator -( MutableBox self, double                                           value ) => Create(self.X, self.Y, self.Z, self.Width - value, self.Height - value, self.Depth - value);
    public static MutableBox operator *( MutableBox self, double                                           value ) => Create(self.X, self.Y, self.Z, self.Width * value, self.Height * value, self.Depth * value);
    public static MutableBox operator /( MutableBox self, double                                           value ) => Create(self.X, self.Y, self.Z, self.Width / value, self.Height / value, self.Depth / value);
}
