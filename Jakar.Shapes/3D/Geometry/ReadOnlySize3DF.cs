// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes;


[DefaultValue(nameof(Zero))]
[JsonModel]
public readonly partial struct ReadOnlySize3DF( float width, float height, float depth ) : ISize3D<ReadOnlySize3DF>, IMathOperators<ReadOnlySize3DF>
{
    public static readonly ReadOnlySize3DF Invalid = new(float.NaN, float.NaN, float.NaN);
    public static readonly ReadOnlySize3DF Zero    = new(0, 0, 0);
    public static readonly ReadOnlySize3DF One     = new(1, 1, 1);

    public readonly float Width  = width;
    public readonly float Height = height;
    public readonly float Depth  = depth;


    static ref readonly ReadOnlySize3DF IShape3D<ReadOnlySize3DF>.Zero    => ref Zero;
    static ref readonly ReadOnlySize3DF IShape3D<ReadOnlySize3DF>.One     => ref One;
    static ref readonly ReadOnlySize3DF IShape3D<ReadOnlySize3DF>.Invalid => ref Invalid;
    bool IValidator.IsValid => this.IsValid();
    ReadOnlySize3D IShapeSize3D.Size => this;
    double IShapeSize3D.Width  => Width;
    double IShapeSize3D.Height => Height;
    double IShapeSize3D.Depth  => Depth;


    public static implicit operator ReadOnlySize3DF( int    value ) => new(value, value, value);
    public static implicit operator ReadOnlySize3DF( long   value ) => new(value, value, value);
    public static implicit operator ReadOnlySize3DF( float  value ) => new(value, value, value);
    public static explicit operator ReadOnlySize3DF( double value ) => new((float)value, (float)value, (float)value);
    public static implicit operator ReadOnlySize3D( ReadOnlySize3DF value ) => new(value.Width, value.Height, value.Depth);
    public static explicit operator ReadOnlySize3DF( ReadOnlySize3D value ) => new((float)value.Width, (float)value.Height, (float)value.Depth);


    [Pure] public static ReadOnlySize3DF Create( double width, double height, double depth ) => new((float)width, (float)height, (float)depth);


    public int CompareTo( ReadOnlySize3DF other )
    {
        int c0 = Width.CompareTo(other.Width);
        if ( c0 != 0 ) { return c0; }

        int c1 = Height.CompareTo(other.Height);
        if ( c1 != 0 ) { return c1; }

        return Depth.CompareTo(other.Depth);
    }
    public int CompareTo( object? other )
    {
        if ( other is null ) { return 1; }

        return other is ReadOnlySize3DF x
                   ? CompareTo(x)
                   : throw new ExpectedValueTypeException(other, typeof(ReadOnlySize3DF));
    }
    public bool   Equals( ReadOnlySize3DF other ) => Width.Equals(other.Width) && Height.Equals(other.Height) && Depth.Equals(other.Depth);
    public override bool   Equals( object? other ) => other is ReadOnlySize3DF x && Equals(x);
    public override int    GetHashCode()           => HashCode.Combine(Width, Height, Depth);
    public override string ToString()              => ToString(null, null);
    public string ToString( string? format, IFormatProvider? formatProvider ) => Shapes3D.Describe(this, format, $"{nameof(ReadOnlySize3DF)}<{nameof(Width)}: {Width}, {nameof(Height)}: {Height}, {nameof(Depth)}: {Depth}>");


    public static bool operator ==( ReadOnlySize3DF? left, ReadOnlySize3DF? right ) => Nullable.Equals(left, right);
    public static bool operator ==( ReadOnlySize3DF  left, ReadOnlySize3DF  right ) => EqualityComparer<ReadOnlySize3DF>.Default.Equals(left, right);
    public static bool operator !=( ReadOnlySize3DF? left, ReadOnlySize3DF? right ) => !Nullable.Equals(left, right);
    public static bool operator !=( ReadOnlySize3DF  left, ReadOnlySize3DF  right ) => !EqualityComparer<ReadOnlySize3DF>.Default.Equals(left, right);
    public static bool operator >( ReadOnlySize3DF  left, ReadOnlySize3DF  right ) => Comparer<ReadOnlySize3DF>.Default.Compare(left, right) > 0;
    public static bool operator >=( ReadOnlySize3DF  left, ReadOnlySize3DF  right ) => Comparer<ReadOnlySize3DF>.Default.Compare(left, right) >= 0;
    public static bool operator <( ReadOnlySize3DF  left, ReadOnlySize3DF  right ) => Comparer<ReadOnlySize3DF>.Default.Compare(left, right) < 0;
    public static bool operator <=( ReadOnlySize3DF  left, ReadOnlySize3DF  right ) => Comparer<ReadOnlySize3DF>.Default.Compare(left, right) <= 0;

    public static ReadOnlySize3DF operator +( ReadOnlySize3DF self, ReadOnlySize3DF                                  value ) => Create(self.Width + value.Width, self.Height + value.Height, self.Depth + value.Depth);
    public static ReadOnlySize3DF operator -( ReadOnlySize3DF self, ReadOnlySize3DF                                  value ) => Create(self.Width - value.Width, self.Height - value.Height, self.Depth - value.Depth);
    public static ReadOnlySize3DF operator *( ReadOnlySize3DF self, ReadOnlySize3DF                                  value ) => Create(self.Width * value.Width, self.Height * value.Height, self.Depth * value.Depth);
    public static ReadOnlySize3DF operator /( ReadOnlySize3DF self, ReadOnlySize3DF                                  value ) => Create(self.Width / value.Width, self.Height / value.Height, self.Depth / value.Depth);
    public static ReadOnlySize3DF operator +( ReadOnlySize3DF self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.Width + value.xOffset, self.Height + value.yOffset, self.Depth + value.zOffset);
    public static ReadOnlySize3DF operator -( ReadOnlySize3DF self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.Width - value.xOffset, self.Height - value.yOffset, self.Depth - value.zOffset);
    public static ReadOnlySize3DF operator *( ReadOnlySize3DF self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.Width * value.xOffset, self.Height * value.yOffset, self.Depth * value.zOffset);
    public static ReadOnlySize3DF operator /( ReadOnlySize3DF self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.Width / value.xOffset, self.Height / value.yOffset, self.Depth / value.zOffset);
    public static ReadOnlySize3DF operator +( ReadOnlySize3DF self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.Width + value.xOffset, self.Height + value.yOffset, self.Depth + value.zOffset);
    public static ReadOnlySize3DF operator -( ReadOnlySize3DF self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.Width - value.xOffset, self.Height - value.yOffset, self.Depth - value.zOffset);
    public static ReadOnlySize3DF operator *( ReadOnlySize3DF self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.Width * value.xOffset, self.Height * value.yOffset, self.Depth * value.zOffset);
    public static ReadOnlySize3DF operator /( ReadOnlySize3DF self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.Width / value.xOffset, self.Height / value.yOffset, self.Depth / value.zOffset);
    public static ReadOnlySize3DF operator +( ReadOnlySize3DF self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.Width + value.xOffset, self.Height + value.yOffset, self.Depth + value.zOffset);
    public static ReadOnlySize3DF operator -( ReadOnlySize3DF self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.Width - value.xOffset, self.Height - value.yOffset, self.Depth - value.zOffset);
    public static ReadOnlySize3DF operator *( ReadOnlySize3DF self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.Width * value.xOffset, self.Height * value.yOffset, self.Depth * value.zOffset);
    public static ReadOnlySize3DF operator /( ReadOnlySize3DF self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.Width / value.xOffset, self.Height / value.yOffset, self.Depth / value.zOffset);
    public static ReadOnlySize3DF operator +( ReadOnlySize3DF self, int                                              value ) => Create(self.Width + value, self.Height + value, self.Depth + value);
    public static ReadOnlySize3DF operator -( ReadOnlySize3DF self, int                                              value ) => Create(self.Width - value, self.Height - value, self.Depth - value);
    public static ReadOnlySize3DF operator *( ReadOnlySize3DF self, int                                              value ) => Create(self.Width * value, self.Height * value, self.Depth * value);
    public static ReadOnlySize3DF operator /( ReadOnlySize3DF self, int                                              value ) => Create(self.Width / value, self.Height / value, self.Depth / value);
    public static ReadOnlySize3DF operator +( ReadOnlySize3DF self, float                                            value ) => Create(self.Width + value, self.Height + value, self.Depth + value);
    public static ReadOnlySize3DF operator -( ReadOnlySize3DF self, float                                            value ) => Create(self.Width - value, self.Height - value, self.Depth - value);
    public static ReadOnlySize3DF operator *( ReadOnlySize3DF self, float                                            value ) => Create(self.Width * value, self.Height * value, self.Depth * value);
    public static ReadOnlySize3DF operator /( ReadOnlySize3DF self, float                                            value ) => Create(self.Width / value, self.Height / value, self.Depth / value);
    public static ReadOnlySize3DF operator +( ReadOnlySize3DF self, double                                           value ) => Create(self.Width + value, self.Height + value, self.Depth + value);
    public static ReadOnlySize3DF operator -( ReadOnlySize3DF self, double                                           value ) => Create(self.Width - value, self.Height - value, self.Depth - value);
    public static ReadOnlySize3DF operator *( ReadOnlySize3DF self, double                                           value ) => Create(self.Width * value, self.Height * value, self.Depth * value);
    public static ReadOnlySize3DF operator /( ReadOnlySize3DF self, double                                           value ) => Create(self.Width / value, self.Height / value, self.Depth / value);
}
