// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes;


/// <summary> A sphere, the 3D counterpart of a circle. </summary>
[DefaultValue(nameof(Zero))]
[JsonModel]
public readonly partial struct Sphere( ReadOnlyPoint3D center, double radius ) : ISphere<Sphere>
{
    public static readonly Sphere Invalid = new(ReadOnlyPoint3D.Invalid, double.NaN);
    public static readonly Sphere Zero    = new(ReadOnlyPoint3D.Zero, 0);
    public static readonly Sphere One     = new(ReadOnlyPoint3D.Zero, 1);

    public readonly ReadOnlyPoint3D Center = center;
    public readonly double          Radius = radius;


    static ref readonly Sphere IShape3D<Sphere>.Zero    => ref Zero;
    static ref readonly Sphere IShape3D<Sphere>.One     => ref One;
    static ref readonly Sphere IShape3D<Sphere>.Invalid => ref Invalid;
    bool IValidator.IsValid => this.IsValid();
    ReadOnlyPoint3D IShapeLocation3D.Location => Center;
    double IShapeLocation3D.X => Center.X;
    double IShapeLocation3D.Y => Center.Y;
    double IShapeLocation3D.Z => Center.Z;
    ReadOnlyPoint3D ISphere<Sphere>.Center => Center;
    double ISphere<Sphere>.Radius => Radius;


    public static implicit operator Sphere( Circle circle ) => new(circle.Center, circle.Radius);
    public static implicit operator Sphere( double radius ) => new(ReadOnlyPoint3D.Zero, radius);
    public static implicit operator Sphere( int    radius ) => new(ReadOnlyPoint3D.Zero, radius);


    [Pure] public static Sphere Create( in ReadOnlyPoint3D center, double radius ) => new(center, radius);


    public int CompareTo( Sphere other )
    {
        int c0 = Center.CompareTo(other.Center);
        if ( c0 != 0 ) { return c0; }

        return Radius.CompareTo(other.Radius);
    }
    public int CompareTo( object? other )
    {
        if ( other is null ) { return 1; }

        return other is Sphere x
                   ? CompareTo(x)
                   : throw new ExpectedValueTypeException(other, typeof(Sphere));
    }
    public bool   Equals( Sphere other ) => Center.Equals(other.Center) && Radius.Equals(other.Radius);
    public override bool   Equals( object? other ) => other is Sphere x && Equals(x);
    public override int    GetHashCode()           => HashCode.Combine(Center, Radius);
    public override string ToString()              => ToString(null, null);
    public string ToString( string? format, IFormatProvider? formatProvider ) => Shapes3D.Describe(this, format, $"{nameof(Sphere)}<{nameof(Center)}: {Center}, {nameof(Radius)}: {Radius}>");


    public static bool operator ==( Sphere? left, Sphere? right ) => Nullable.Equals(left, right);
    public static bool operator ==( Sphere  left, Sphere  right ) => EqualityComparer<Sphere>.Default.Equals(left, right);
    public static bool operator !=( Sphere? left, Sphere? right ) => !Nullable.Equals(left, right);
    public static bool operator !=( Sphere  left, Sphere  right ) => !EqualityComparer<Sphere>.Default.Equals(left, right);
    public static bool operator >( Sphere  left, Sphere  right ) => Comparer<Sphere>.Default.Compare(left, right) > 0;
    public static bool operator >=( Sphere  left, Sphere  right ) => Comparer<Sphere>.Default.Compare(left, right) >= 0;
    public static bool operator <( Sphere  left, Sphere  right ) => Comparer<Sphere>.Default.Compare(left, right) < 0;
    public static bool operator <=( Sphere  left, Sphere  right ) => Comparer<Sphere>.Default.Compare(left, right) <= 0;

    public static Sphere operator +( Sphere self, (int xOffset, int yOffset, int zOffset)          value ) => self.Translate(value.xOffset, value.yOffset, value.zOffset);
    public static Sphere operator -( Sphere self, (int xOffset, int yOffset, int zOffset)          value ) => self.Translate(-value.xOffset, -value.yOffset, -value.zOffset);
    public static Sphere operator *( Sphere self, (int xOffset, int yOffset, int zOffset)          value ) => self.MoveTo(self.Center * value);
    public static Sphere operator /( Sphere self, (int xOffset, int yOffset, int zOffset)          value ) => self.MoveTo(self.Center / value);
    public static Sphere operator +( Sphere self, (float xOffset, float yOffset, float zOffset)    value ) => self.Translate(value.xOffset, value.yOffset, value.zOffset);
    public static Sphere operator -( Sphere self, (float xOffset, float yOffset, float zOffset)    value ) => self.Translate(-value.xOffset, -value.yOffset, -value.zOffset);
    public static Sphere operator *( Sphere self, (float xOffset, float yOffset, float zOffset)    value ) => self.MoveTo(self.Center * value);
    public static Sphere operator /( Sphere self, (float xOffset, float yOffset, float zOffset)    value ) => self.MoveTo(self.Center / value);
    public static Sphere operator +( Sphere self, (double xOffset, double yOffset, double zOffset) value ) => self.Translate(value.xOffset, value.yOffset, value.zOffset);
    public static Sphere operator -( Sphere self, (double xOffset, double yOffset, double zOffset) value ) => self.Translate(-value.xOffset, -value.yOffset, -value.zOffset);
    public static Sphere operator *( Sphere self, (double xOffset, double yOffset, double zOffset) value ) => self.MoveTo(self.Center * value);
    public static Sphere operator /( Sphere self, (double xOffset, double yOffset, double zOffset) value ) => self.MoveTo(self.Center / value);
    public static Sphere operator +( Sphere self, int                                              value ) => self.Grow(value);
    public static Sphere operator -( Sphere self, int                                              value ) => self.Grow(-value);
    public static Sphere operator *( Sphere self, int                                              value ) => self.Scale(value);
    public static Sphere operator /( Sphere self, int                                              value ) => self.Scale(1.0 / value);
    public static Sphere operator +( Sphere self, float                                            value ) => self.Grow(value);
    public static Sphere operator -( Sphere self, float                                            value ) => self.Grow(-value);
    public static Sphere operator *( Sphere self, float                                            value ) => self.Scale(value);
    public static Sphere operator /( Sphere self, float                                            value ) => self.Scale(1.0 / value);
    public static Sphere operator +( Sphere self, double                                           value ) => self.Grow(value);
    public static Sphere operator -( Sphere self, double                                           value ) => self.Grow(-value);
    public static Sphere operator *( Sphere self, double                                           value ) => self.Scale(value);
    public static Sphere operator /( Sphere self, double                                           value ) => self.Scale(1.0 / value);
}
