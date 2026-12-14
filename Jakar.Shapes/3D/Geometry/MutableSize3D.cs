// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes;


/// <summary> A three-dimensional size whose dimensions can be changed in place. </summary>
[DefaultValue(nameof(Zero))]
[JsonModel]
public partial struct MutableSize3D( double width, double height, double depth ) : ISize3D<MutableSize3D>, IMathOperators<MutableSize3D>
{
    public static readonly MutableSize3D Invalid = new(double.NaN, double.NaN, double.NaN);
    public static readonly MutableSize3D Zero    = new(0, 0, 0);
    public static readonly MutableSize3D One     = new(1, 1, 1);

    public double Width  { get; set; } = width;
    public double Height { get; set; } = height;
    public double Depth  { get; set; } = depth;


    static ref readonly MutableSize3D IShape3D<MutableSize3D>.Zero    => ref Zero;
    static ref readonly MutableSize3D IShape3D<MutableSize3D>.One     => ref One;
    static ref readonly MutableSize3D IShape3D<MutableSize3D>.Invalid => ref Invalid;
    bool IValidator.IsValid => this.IsValid();
    ReadOnlySize3D IShapeSize3D.Size => this;


    public static implicit operator ReadOnlySize3D( MutableSize3D value ) => new(value.Width, value.Height, value.Depth);
    public static implicit operator MutableSize3D( ReadOnlySize3D value ) => new(value.Width, value.Height, value.Depth);
    public static implicit operator MutableSize3D( ReadOnlySize3DF value ) => new(value.Width, value.Height, value.Depth);
    public static implicit operator MutableSize3D( int    value ) => new(value, value, value);
    public static implicit operator MutableSize3D( long   value ) => new(value, value, value);
    public static implicit operator MutableSize3D( float  value ) => new(value, value, value);
    public static implicit operator MutableSize3D( double value ) => new(value, value, value);


    [Pure] public static MutableSize3D Create( double width, double height, double depth ) => new(width, height, depth);


    public readonly int CompareTo( MutableSize3D other )
    {
        int c0 = Width.CompareTo(other.Width);
        if ( c0 != 0 ) { return c0; }

        int c1 = Height.CompareTo(other.Height);
        if ( c1 != 0 ) { return c1; }

        return Depth.CompareTo(other.Depth);
    }
    public readonly int CompareTo( object? other )
    {
        if ( other is null ) { return 1; }

        return other is MutableSize3D x
                   ? CompareTo(x)
                   : throw new ExpectedValueTypeException(other, typeof(MutableSize3D));
    }
    public readonly bool   Equals( MutableSize3D other ) => Width.Equals(other.Width) && Height.Equals(other.Height) && Depth.Equals(other.Depth);
    public override bool   Equals( object? other ) => other is MutableSize3D x && Equals(x);
    public override int    GetHashCode()           => HashCode.Combine(Width, Height, Depth);
    public override string ToString()              => ToString(null, null);
    public readonly string ToString( string? format, IFormatProvider? formatProvider ) => Shapes3D.Describe(this, format, $"{nameof(MutableSize3D)}<{nameof(Width)}: {Width}, {nameof(Height)}: {Height}, {nameof(Depth)}: {Depth}>");


    public static bool operator ==( MutableSize3D? left, MutableSize3D? right ) => Nullable.Equals(left, right);
    public static bool operator ==( MutableSize3D  left, MutableSize3D  right ) => EqualityComparer<MutableSize3D>.Default.Equals(left, right);
    public static bool operator !=( MutableSize3D? left, MutableSize3D? right ) => !Nullable.Equals(left, right);
    public static bool operator !=( MutableSize3D  left, MutableSize3D  right ) => !EqualityComparer<MutableSize3D>.Default.Equals(left, right);
    public static bool operator >( MutableSize3D  left, MutableSize3D  right ) => Comparer<MutableSize3D>.Default.Compare(left, right) > 0;
    public static bool operator >=( MutableSize3D  left, MutableSize3D  right ) => Comparer<MutableSize3D>.Default.Compare(left, right) >= 0;
    public static bool operator <( MutableSize3D  left, MutableSize3D  right ) => Comparer<MutableSize3D>.Default.Compare(left, right) < 0;
    public static bool operator <=( MutableSize3D  left, MutableSize3D  right ) => Comparer<MutableSize3D>.Default.Compare(left, right) <= 0;

    public static MutableSize3D operator +( MutableSize3D self, MutableSize3D                                    value ) => Create(self.Width + value.Width, self.Height + value.Height, self.Depth + value.Depth);
    public static MutableSize3D operator -( MutableSize3D self, MutableSize3D                                    value ) => Create(self.Width - value.Width, self.Height - value.Height, self.Depth - value.Depth);
    public static MutableSize3D operator *( MutableSize3D self, MutableSize3D                                    value ) => Create(self.Width * value.Width, self.Height * value.Height, self.Depth * value.Depth);
    public static MutableSize3D operator /( MutableSize3D self, MutableSize3D                                    value ) => Create(self.Width / value.Width, self.Height / value.Height, self.Depth / value.Depth);
    public static MutableSize3D operator +( MutableSize3D self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.Width + value.xOffset, self.Height + value.yOffset, self.Depth + value.zOffset);
    public static MutableSize3D operator -( MutableSize3D self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.Width - value.xOffset, self.Height - value.yOffset, self.Depth - value.zOffset);
    public static MutableSize3D operator *( MutableSize3D self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.Width * value.xOffset, self.Height * value.yOffset, self.Depth * value.zOffset);
    public static MutableSize3D operator /( MutableSize3D self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.Width / value.xOffset, self.Height / value.yOffset, self.Depth / value.zOffset);
    public static MutableSize3D operator +( MutableSize3D self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.Width + value.xOffset, self.Height + value.yOffset, self.Depth + value.zOffset);
    public static MutableSize3D operator -( MutableSize3D self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.Width - value.xOffset, self.Height - value.yOffset, self.Depth - value.zOffset);
    public static MutableSize3D operator *( MutableSize3D self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.Width * value.xOffset, self.Height * value.yOffset, self.Depth * value.zOffset);
    public static MutableSize3D operator /( MutableSize3D self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.Width / value.xOffset, self.Height / value.yOffset, self.Depth / value.zOffset);
    public static MutableSize3D operator +( MutableSize3D self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.Width + value.xOffset, self.Height + value.yOffset, self.Depth + value.zOffset);
    public static MutableSize3D operator -( MutableSize3D self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.Width - value.xOffset, self.Height - value.yOffset, self.Depth - value.zOffset);
    public static MutableSize3D operator *( MutableSize3D self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.Width * value.xOffset, self.Height * value.yOffset, self.Depth * value.zOffset);
    public static MutableSize3D operator /( MutableSize3D self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.Width / value.xOffset, self.Height / value.yOffset, self.Depth / value.zOffset);
    public static MutableSize3D operator +( MutableSize3D self, int                                              value ) => Create(self.Width + value, self.Height + value, self.Depth + value);
    public static MutableSize3D operator -( MutableSize3D self, int                                              value ) => Create(self.Width - value, self.Height - value, self.Depth - value);
    public static MutableSize3D operator *( MutableSize3D self, int                                              value ) => Create(self.Width * value, self.Height * value, self.Depth * value);
    public static MutableSize3D operator /( MutableSize3D self, int                                              value ) => Create(self.Width / value, self.Height / value, self.Depth / value);
    public static MutableSize3D operator +( MutableSize3D self, float                                            value ) => Create(self.Width + value, self.Height + value, self.Depth + value);
    public static MutableSize3D operator -( MutableSize3D self, float                                            value ) => Create(self.Width - value, self.Height - value, self.Depth - value);
    public static MutableSize3D operator *( MutableSize3D self, float                                            value ) => Create(self.Width * value, self.Height * value, self.Depth * value);
    public static MutableSize3D operator /( MutableSize3D self, float                                            value ) => Create(self.Width / value, self.Height / value, self.Depth / value);
    public static MutableSize3D operator +( MutableSize3D self, double                                           value ) => Create(self.Width + value, self.Height + value, self.Depth + value);
    public static MutableSize3D operator -( MutableSize3D self, double                                           value ) => Create(self.Width - value, self.Height - value, self.Depth - value);
    public static MutableSize3D operator *( MutableSize3D self, double                                           value ) => Create(self.Width * value, self.Height * value, self.Depth * value);
    public static MutableSize3D operator /( MutableSize3D self, double                                           value ) => Create(self.Width / value, self.Height / value, self.Depth / value);
}
