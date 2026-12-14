// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes;


/// <summary> An axis-aligned ellipsoid, the 3D counterpart of an ellipse. A <see cref="Sphere"/> is the special case where all three radii are equal. </summary>
[DefaultValue(nameof(Zero))]
[JsonModel]
public readonly partial struct Ellipsoid( ReadOnlyPoint3D center, double radiusX, double radiusY, double radiusZ ) : IEllipsoid<Ellipsoid>
{
    public static readonly Ellipsoid Invalid = new(ReadOnlyPoint3D.Invalid, double.NaN, double.NaN, double.NaN);
    public static readonly Ellipsoid Zero    = new(ReadOnlyPoint3D.Zero, 0, 0, 0);
    public static readonly Ellipsoid One     = new(ReadOnlyPoint3D.Zero, 1, 1, 1);

    public readonly ReadOnlyPoint3D Center  = center;
    public readonly double          RadiusX = radiusX;
    public readonly double          RadiusY = radiusY;
    public readonly double          RadiusZ = radiusZ;


    static ref readonly Ellipsoid IShape3D<Ellipsoid>.Zero    => ref Zero;
    static ref readonly Ellipsoid IShape3D<Ellipsoid>.One     => ref One;
    static ref readonly Ellipsoid IShape3D<Ellipsoid>.Invalid => ref Invalid;
    bool IValidator.IsValid => this.IsValid();
    ReadOnlyPoint3D IShapeLocation3D.Location => Center;
    double IShapeLocation3D.X => Center.X;
    double IShapeLocation3D.Y => Center.Y;
    double IShapeLocation3D.Z => Center.Z;
    ReadOnlyPoint3D IEllipsoid<Ellipsoid>.Center  => Center;
    double IEllipsoid<Ellipsoid>.RadiusX => RadiusX;
    double IEllipsoid<Ellipsoid>.RadiusY => RadiusY;
    double IEllipsoid<Ellipsoid>.RadiusZ => RadiusZ;


    public static implicit operator Ellipsoid( Sphere sphere ) => new(sphere.Center, sphere.Radius, sphere.Radius, sphere.Radius);
    public static implicit operator Ellipsoid( double radius ) => new(ReadOnlyPoint3D.Zero, radius, radius, radius);
    public static implicit operator Ellipsoid( int    radius ) => new(ReadOnlyPoint3D.Zero, radius, radius, radius);


    [Pure] public static Ellipsoid Create( in ReadOnlyPoint3D center, double radiusX, double radiusY, double radiusZ ) => new(center, radiusX, radiusY, radiusZ);


    public int CompareTo( Ellipsoid other )
    {
        int c0 = Center.CompareTo(other.Center);
        if ( c0 != 0 ) { return c0; }

        int c1 = RadiusX.CompareTo(other.RadiusX);
        if ( c1 != 0 ) { return c1; }

        int c2 = RadiusY.CompareTo(other.RadiusY);
        if ( c2 != 0 ) { return c2; }

        return RadiusZ.CompareTo(other.RadiusZ);
    }
    public int CompareTo( object? other )
    {
        if ( other is null ) { return 1; }

        return other is Ellipsoid x
                   ? CompareTo(x)
                   : throw new ExpectedValueTypeException(other, typeof(Ellipsoid));
    }
    public bool   Equals( Ellipsoid other ) => Center.Equals(other.Center) && RadiusX.Equals(other.RadiusX) && RadiusY.Equals(other.RadiusY) && RadiusZ.Equals(other.RadiusZ);
    public override bool   Equals( object? other ) => other is Ellipsoid x && Equals(x);
    public override int    GetHashCode()           => HashCode.Combine(Center, RadiusX, RadiusY, RadiusZ);
    public override string ToString()              => ToString(null, null);
    public string ToString( string? format, IFormatProvider? formatProvider ) => Shapes3D.Describe(this, format, $"{nameof(Ellipsoid)}<{nameof(Center)}: {Center}, {nameof(RadiusX)}: {RadiusX}, {nameof(RadiusY)}: {RadiusY}, {nameof(RadiusZ)}: {RadiusZ}>");


    public static bool operator ==( Ellipsoid? left, Ellipsoid? right ) => Nullable.Equals(left, right);
    public static bool operator ==( Ellipsoid  left, Ellipsoid  right ) => EqualityComparer<Ellipsoid>.Default.Equals(left, right);
    public static bool operator !=( Ellipsoid? left, Ellipsoid? right ) => !Nullable.Equals(left, right);
    public static bool operator !=( Ellipsoid  left, Ellipsoid  right ) => !EqualityComparer<Ellipsoid>.Default.Equals(left, right);
    public static bool operator >( Ellipsoid  left, Ellipsoid  right ) => Comparer<Ellipsoid>.Default.Compare(left, right) > 0;
    public static bool operator >=( Ellipsoid  left, Ellipsoid  right ) => Comparer<Ellipsoid>.Default.Compare(left, right) >= 0;
    public static bool operator <( Ellipsoid  left, Ellipsoid  right ) => Comparer<Ellipsoid>.Default.Compare(left, right) < 0;
    public static bool operator <=( Ellipsoid  left, Ellipsoid  right ) => Comparer<Ellipsoid>.Default.Compare(left, right) <= 0;

    public static Ellipsoid operator +( Ellipsoid self, (int xOffset, int yOffset, int zOffset)          value ) => self.Translate(value.xOffset, value.yOffset, value.zOffset);
    public static Ellipsoid operator -( Ellipsoid self, (int xOffset, int yOffset, int zOffset)          value ) => self.Translate(-value.xOffset, -value.yOffset, -value.zOffset);
    public static Ellipsoid operator *( Ellipsoid self, (int xOffset, int yOffset, int zOffset)          value ) => self.MoveTo(self.Center * value);
    public static Ellipsoid operator /( Ellipsoid self, (int xOffset, int yOffset, int zOffset)          value ) => self.MoveTo(self.Center / value);
    public static Ellipsoid operator +( Ellipsoid self, (float xOffset, float yOffset, float zOffset)    value ) => self.Translate(value.xOffset, value.yOffset, value.zOffset);
    public static Ellipsoid operator -( Ellipsoid self, (float xOffset, float yOffset, float zOffset)    value ) => self.Translate(-value.xOffset, -value.yOffset, -value.zOffset);
    public static Ellipsoid operator *( Ellipsoid self, (float xOffset, float yOffset, float zOffset)    value ) => self.MoveTo(self.Center * value);
    public static Ellipsoid operator /( Ellipsoid self, (float xOffset, float yOffset, float zOffset)    value ) => self.MoveTo(self.Center / value);
    public static Ellipsoid operator +( Ellipsoid self, (double xOffset, double yOffset, double zOffset) value ) => self.Translate(value.xOffset, value.yOffset, value.zOffset);
    public static Ellipsoid operator -( Ellipsoid self, (double xOffset, double yOffset, double zOffset) value ) => self.Translate(-value.xOffset, -value.yOffset, -value.zOffset);
    public static Ellipsoid operator *( Ellipsoid self, (double xOffset, double yOffset, double zOffset) value ) => self.MoveTo(self.Center * value);
    public static Ellipsoid operator /( Ellipsoid self, (double xOffset, double yOffset, double zOffset) value ) => self.MoveTo(self.Center / value);
    public static Ellipsoid operator +( Ellipsoid self, int                                              value ) => self.Grow(value);
    public static Ellipsoid operator -( Ellipsoid self, int                                              value ) => self.Grow(-value);
    public static Ellipsoid operator *( Ellipsoid self, int                                              value ) => self.Scale(value);
    public static Ellipsoid operator /( Ellipsoid self, int                                              value ) => self.Scale(1.0 / value);
    public static Ellipsoid operator +( Ellipsoid self, float                                            value ) => self.Grow(value);
    public static Ellipsoid operator -( Ellipsoid self, float                                            value ) => self.Grow(-value);
    public static Ellipsoid operator *( Ellipsoid self, float                                            value ) => self.Scale(value);
    public static Ellipsoid operator /( Ellipsoid self, float                                            value ) => self.Scale(1.0 / value);
    public static Ellipsoid operator +( Ellipsoid self, double                                           value ) => self.Grow(value);
    public static Ellipsoid operator -( Ellipsoid self, double                                           value ) => self.Grow(-value);
    public static Ellipsoid operator *( Ellipsoid self, double                                           value ) => self.Scale(value);
    public static Ellipsoid operator /( Ellipsoid self, double                                           value ) => self.Scale(1.0 / value);
}
