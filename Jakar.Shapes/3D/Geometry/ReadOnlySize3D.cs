// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes;


[DefaultValue(nameof(Zero))]
[JsonModel]
public readonly partial struct ReadOnlySize3D( double width, double height, double depth ) : ISize3D<ReadOnlySize3D>, IMathOperators<ReadOnlySize3D>
{
    public static readonly ReadOnlySize3D Invalid = new(double.NaN, double.NaN, double.NaN);
    public static readonly ReadOnlySize3D Zero    = new(0, 0, 0);
    public static readonly ReadOnlySize3D One     = new(1, 1, 1);

    public readonly double Width  = width;
    public readonly double Height = height;
    public readonly double Depth  = depth;


    static ref readonly ReadOnlySize3D IShape3D<ReadOnlySize3D>.Zero    => ref Zero;
    static ref readonly ReadOnlySize3D IShape3D<ReadOnlySize3D>.One     => ref One;
    static ref readonly ReadOnlySize3D IShape3D<ReadOnlySize3D>.Invalid => ref Invalid;
    bool IValidator.IsValid => this.IsValid();
    ReadOnlySize3D IShapeSize3D.Size => this;
    double IShapeSize3D.Width  => Width;
    double IShapeSize3D.Height => Height;
    double IShapeSize3D.Depth  => Depth;


    public static implicit operator ReadOnlySize3D( int    value ) => new(value, value, value);
    public static implicit operator ReadOnlySize3D( long   value ) => new(value, value, value);
    public static implicit operator ReadOnlySize3D( float  value ) => new(value, value, value);
    public static implicit operator ReadOnlySize3D( double value ) => new(value, value, value);


    [Pure] public static ReadOnlySize3D Create( double width, double height, double depth ) => new(width, height, depth);


    public int CompareTo( ReadOnlySize3D other )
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

        return other is ReadOnlySize3D x
                   ? CompareTo(x)
                   : throw new ExpectedValueTypeException(other, typeof(ReadOnlySize3D));
    }
    public bool   Equals( ReadOnlySize3D other ) => Width.Equals(other.Width) && Height.Equals(other.Height) && Depth.Equals(other.Depth);
    public override bool   Equals( object? other ) => other is ReadOnlySize3D x && Equals(x);
    public override int    GetHashCode()           => HashCode.Combine(Width, Height, Depth);
    public override string ToString()              => ToString(null, null);
    public string ToString( string? format, IFormatProvider? formatProvider ) => Shapes3D.Describe(this, format, $"{nameof(ReadOnlySize3D)}<{nameof(Width)}: {Width}, {nameof(Height)}: {Height}, {nameof(Depth)}: {Depth}>");


    public static bool operator ==( ReadOnlySize3D? left, ReadOnlySize3D? right ) => Nullable.Equals(left, right);
    public static bool operator ==( ReadOnlySize3D  left, ReadOnlySize3D  right ) => EqualityComparer<ReadOnlySize3D>.Default.Equals(left, right);
    public static bool operator !=( ReadOnlySize3D? left, ReadOnlySize3D? right ) => !Nullable.Equals(left, right);
    public static bool operator !=( ReadOnlySize3D  left, ReadOnlySize3D  right ) => !EqualityComparer<ReadOnlySize3D>.Default.Equals(left, right);
    public static bool operator >( ReadOnlySize3D  left, ReadOnlySize3D  right ) => Comparer<ReadOnlySize3D>.Default.Compare(left, right) > 0;
    public static bool operator >=( ReadOnlySize3D  left, ReadOnlySize3D  right ) => Comparer<ReadOnlySize3D>.Default.Compare(left, right) >= 0;
    public static bool operator <( ReadOnlySize3D  left, ReadOnlySize3D  right ) => Comparer<ReadOnlySize3D>.Default.Compare(left, right) < 0;
    public static bool operator <=( ReadOnlySize3D  left, ReadOnlySize3D  right ) => Comparer<ReadOnlySize3D>.Default.Compare(left, right) <= 0;

    public static ReadOnlySize3D operator +( ReadOnlySize3D self, ReadOnlySize3D                                   value ) => Create(self.Width + value.Width, self.Height + value.Height, self.Depth + value.Depth);
    public static ReadOnlySize3D operator -( ReadOnlySize3D self, ReadOnlySize3D                                   value ) => Create(self.Width - value.Width, self.Height - value.Height, self.Depth - value.Depth);
    public static ReadOnlySize3D operator *( ReadOnlySize3D self, ReadOnlySize3D                                   value ) => Create(self.Width * value.Width, self.Height * value.Height, self.Depth * value.Depth);
    public static ReadOnlySize3D operator /( ReadOnlySize3D self, ReadOnlySize3D                                   value ) => Create(self.Width / value.Width, self.Height / value.Height, self.Depth / value.Depth);
    public static ReadOnlySize3D operator +( ReadOnlySize3D self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.Width + value.xOffset, self.Height + value.yOffset, self.Depth + value.zOffset);
    public static ReadOnlySize3D operator -( ReadOnlySize3D self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.Width - value.xOffset, self.Height - value.yOffset, self.Depth - value.zOffset);
    public static ReadOnlySize3D operator *( ReadOnlySize3D self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.Width * value.xOffset, self.Height * value.yOffset, self.Depth * value.zOffset);
    public static ReadOnlySize3D operator /( ReadOnlySize3D self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.Width / value.xOffset, self.Height / value.yOffset, self.Depth / value.zOffset);
    public static ReadOnlySize3D operator +( ReadOnlySize3D self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.Width + value.xOffset, self.Height + value.yOffset, self.Depth + value.zOffset);
    public static ReadOnlySize3D operator -( ReadOnlySize3D self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.Width - value.xOffset, self.Height - value.yOffset, self.Depth - value.zOffset);
    public static ReadOnlySize3D operator *( ReadOnlySize3D self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.Width * value.xOffset, self.Height * value.yOffset, self.Depth * value.zOffset);
    public static ReadOnlySize3D operator /( ReadOnlySize3D self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.Width / value.xOffset, self.Height / value.yOffset, self.Depth / value.zOffset);
    public static ReadOnlySize3D operator +( ReadOnlySize3D self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.Width + value.xOffset, self.Height + value.yOffset, self.Depth + value.zOffset);
    public static ReadOnlySize3D operator -( ReadOnlySize3D self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.Width - value.xOffset, self.Height - value.yOffset, self.Depth - value.zOffset);
    public static ReadOnlySize3D operator *( ReadOnlySize3D self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.Width * value.xOffset, self.Height * value.yOffset, self.Depth * value.zOffset);
    public static ReadOnlySize3D operator /( ReadOnlySize3D self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.Width / value.xOffset, self.Height / value.yOffset, self.Depth / value.zOffset);
    public static ReadOnlySize3D operator +( ReadOnlySize3D self, int                                              value ) => Create(self.Width + value, self.Height + value, self.Depth + value);
    public static ReadOnlySize3D operator -( ReadOnlySize3D self, int                                              value ) => Create(self.Width - value, self.Height - value, self.Depth - value);
    public static ReadOnlySize3D operator *( ReadOnlySize3D self, int                                              value ) => Create(self.Width * value, self.Height * value, self.Depth * value);
    public static ReadOnlySize3D operator /( ReadOnlySize3D self, int                                              value ) => Create(self.Width / value, self.Height / value, self.Depth / value);
    public static ReadOnlySize3D operator +( ReadOnlySize3D self, float                                            value ) => Create(self.Width + value, self.Height + value, self.Depth + value);
    public static ReadOnlySize3D operator -( ReadOnlySize3D self, float                                            value ) => Create(self.Width - value, self.Height - value, self.Depth - value);
    public static ReadOnlySize3D operator *( ReadOnlySize3D self, float                                            value ) => Create(self.Width * value, self.Height * value, self.Depth * value);
    public static ReadOnlySize3D operator /( ReadOnlySize3D self, float                                            value ) => Create(self.Width / value, self.Height / value, self.Depth / value);
    public static ReadOnlySize3D operator +( ReadOnlySize3D self, double                                           value ) => Create(self.Width + value, self.Height + value, self.Depth + value);
    public static ReadOnlySize3D operator -( ReadOnlySize3D self, double                                           value ) => Create(self.Width - value, self.Height - value, self.Depth - value);
    public static ReadOnlySize3D operator *( ReadOnlySize3D self, double                                           value ) => Create(self.Width * value, self.Height * value, self.Depth * value);
    public static ReadOnlySize3D operator /( ReadOnlySize3D self, double                                           value ) => Create(self.Width / value, self.Height / value, self.Depth / value);
}
