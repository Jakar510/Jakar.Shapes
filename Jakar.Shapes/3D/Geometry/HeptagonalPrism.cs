// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes;


/// <summary> A right prism with regular heptagon ends: a <see cref="Heptagon"/> extruded along the Z axis. </summary>
[DefaultValue(nameof(Zero))]
[JsonModel]
public readonly partial struct HeptagonalPrism( ReadOnlyPoint3D center, double circumradius, double height, Radians rotation ) : IRegularPrism<HeptagonalPrism>
{
    /// <summary> Number of sides of each end, always 7. </summary>
    public const int SIDES = 7;


    public static readonly HeptagonalPrism Invalid = new(ReadOnlyPoint3D.Invalid, double.NaN, double.NaN, Radians.Zero);
    public static readonly HeptagonalPrism Zero    = new(ReadOnlyPoint3D.Zero, 0, 0, Radians.Zero);
    public static readonly HeptagonalPrism One     = new(ReadOnlyPoint3D.Zero, 1, 1, Radians.Zero);

    public readonly ReadOnlyPoint3D Center       = center;
    public readonly double          Circumradius = circumradius;
    public readonly double          Height       = height;
    public readonly Radians         Rotation     = rotation;


    static ref readonly HeptagonalPrism IShape3D<HeptagonalPrism>.Zero    => ref Zero;
    static ref readonly HeptagonalPrism IShape3D<HeptagonalPrism>.One     => ref One;
    static ref readonly HeptagonalPrism IShape3D<HeptagonalPrism>.Invalid => ref Invalid;
    bool IValidator.IsValid => this.IsValid();
    static int IRegularPrism<HeptagonalPrism>.SideCount => SIDES;
    ReadOnlyPoint3D IShapeLocation3D.Location => Center;
    double IShapeLocation3D.X => Center.X;
    double IShapeLocation3D.Y => Center.Y;
    double IShapeLocation3D.Z => Center.Z;
    ReadOnlyPoint3D IRegularPrism<HeptagonalPrism>.Center       => Center;
    double IRegularPrism<HeptagonalPrism>.Circumradius => Circumradius;
    double IRegularPrism<HeptagonalPrism>.Height       => Height;
    Radians IRegularPrism<HeptagonalPrism>.Rotation     => Rotation;

    /// <summary> One end of the prism as a 2D <see cref="Heptagon"/>, dropping Z. </summary>
    [JsonMember(Ignore = true)] public Heptagon Base => new(new ReadOnlyPoint(Center.X, Center.Y), Circumradius, Rotation);


    public HeptagonalPrism( ReadOnlyPoint3D center, double circumradius, double height ) : this(center, circumradius, height, Radians.Zero) { }


    /// <summary> Extrudes <paramref name="polygon"/> by <paramref name="height"/>, centred on Z = <paramref name="z"/>. </summary>
    public HeptagonalPrism( in Heptagon polygon, double height, double z = 0 ) : this(new ReadOnlyPoint3D(polygon.Center.X, polygon.Center.Y, z), polygon.Circumradius, height, polygon.Rotation) { }


    [Pure] public static HeptagonalPrism Create( in ReadOnlyPoint3D center, double circumradius, double height, Radians rotation ) => new(center, circumradius, height, rotation);
    [Pure] public static HeptagonalPrism Create( in ReadOnlyPoint3D center, double circumradius, double height )                   => new(center, circumradius, height, Radians.Zero);

    /// <summary> Builds the prism from the length of one side of an end rather than the circumradius. </summary>
    [Pure] public static HeptagonalPrism FromSideLength( in ReadOnlyPoint3D center, double sideLength, double height ) => new(center, sideLength / ( 2 * Math.Sin(Math.PI / SIDES) ), height, Radians.Zero);


    public int CompareTo( HeptagonalPrism other )
    {
        int c0 = Center.CompareTo(other.Center);
        if ( c0 != 0 ) { return c0; }

        int c1 = Circumradius.CompareTo(other.Circumradius);
        if ( c1 != 0 ) { return c1; }

        int c2 = Height.CompareTo(other.Height);
        if ( c2 != 0 ) { return c2; }

        return Rotation.Value.CompareTo(other.Rotation.Value);
    }
    public int CompareTo( object? other )
    {
        if ( other is null ) { return 1; }

        return other is HeptagonalPrism x
                   ? CompareTo(x)
                   : throw new ExpectedValueTypeException(other, typeof(HeptagonalPrism));
    }
    public bool   Equals( HeptagonalPrism other ) => Center.Equals(other.Center) && Circumradius.Equals(other.Circumradius) && Height.Equals(other.Height) && Rotation.Equals(other.Rotation);
    public override bool   Equals( object? other ) => other is HeptagonalPrism x && Equals(x);
    public override int    GetHashCode()           => HashCode.Combine(Center, Circumradius, Height, Rotation);
    public override string ToString()              => ToString(null, null);
    public string ToString( string? format, IFormatProvider? formatProvider ) => Shapes3D.Describe(this, format, $"{nameof(HeptagonalPrism)}<{nameof(Center)}: {Center}, {nameof(Circumradius)}: {Circumradius}, {nameof(Height)}: {Height}, {nameof(Rotation)}: {Rotation}>");


    public static bool operator ==( HeptagonalPrism? left, HeptagonalPrism? right ) => Nullable.Equals(left, right);
    public static bool operator ==( HeptagonalPrism  left, HeptagonalPrism  right ) => EqualityComparer<HeptagonalPrism>.Default.Equals(left, right);
    public static bool operator !=( HeptagonalPrism? left, HeptagonalPrism? right ) => !Nullable.Equals(left, right);
    public static bool operator !=( HeptagonalPrism  left, HeptagonalPrism  right ) => !EqualityComparer<HeptagonalPrism>.Default.Equals(left, right);
    public static bool operator >( HeptagonalPrism  left, HeptagonalPrism  right ) => Comparer<HeptagonalPrism>.Default.Compare(left, right) > 0;
    public static bool operator >=( HeptagonalPrism  left, HeptagonalPrism  right ) => Comparer<HeptagonalPrism>.Default.Compare(left, right) >= 0;
    public static bool operator <( HeptagonalPrism  left, HeptagonalPrism  right ) => Comparer<HeptagonalPrism>.Default.Compare(left, right) < 0;
    public static bool operator <=( HeptagonalPrism  left, HeptagonalPrism  right ) => Comparer<HeptagonalPrism>.Default.Compare(left, right) <= 0;

    public static HeptagonalPrism operator +( HeptagonalPrism self, (int xOffset, int yOffset, int zOffset)          value ) => self.Translate(value.xOffset, value.yOffset, value.zOffset);
    public static HeptagonalPrism operator -( HeptagonalPrism self, (int xOffset, int yOffset, int zOffset)          value ) => self.Translate(-value.xOffset, -value.yOffset, -value.zOffset);
    public static HeptagonalPrism operator *( HeptagonalPrism self, (int xOffset, int yOffset, int zOffset)          value ) => self.MoveTo(self.Center * value);
    public static HeptagonalPrism operator /( HeptagonalPrism self, (int xOffset, int yOffset, int zOffset)          value ) => self.MoveTo(self.Center / value);
    public static HeptagonalPrism operator +( HeptagonalPrism self, (float xOffset, float yOffset, float zOffset)    value ) => self.Translate(value.xOffset, value.yOffset, value.zOffset);
    public static HeptagonalPrism operator -( HeptagonalPrism self, (float xOffset, float yOffset, float zOffset)    value ) => self.Translate(-value.xOffset, -value.yOffset, -value.zOffset);
    public static HeptagonalPrism operator *( HeptagonalPrism self, (float xOffset, float yOffset, float zOffset)    value ) => self.MoveTo(self.Center * value);
    public static HeptagonalPrism operator /( HeptagonalPrism self, (float xOffset, float yOffset, float zOffset)    value ) => self.MoveTo(self.Center / value);
    public static HeptagonalPrism operator +( HeptagonalPrism self, (double xOffset, double yOffset, double zOffset) value ) => self.Translate(value.xOffset, value.yOffset, value.zOffset);
    public static HeptagonalPrism operator -( HeptagonalPrism self, (double xOffset, double yOffset, double zOffset) value ) => self.Translate(-value.xOffset, -value.yOffset, -value.zOffset);
    public static HeptagonalPrism operator *( HeptagonalPrism self, (double xOffset, double yOffset, double zOffset) value ) => self.MoveTo(self.Center * value);
    public static HeptagonalPrism operator /( HeptagonalPrism self, (double xOffset, double yOffset, double zOffset) value ) => self.MoveTo(self.Center / value);
    public static HeptagonalPrism operator +( HeptagonalPrism self, int                                              value ) => self.Grow(value);
    public static HeptagonalPrism operator -( HeptagonalPrism self, int                                              value ) => self.Grow(-value);
    public static HeptagonalPrism operator *( HeptagonalPrism self, int                                              value ) => self.Scale(value);
    public static HeptagonalPrism operator /( HeptagonalPrism self, int                                              value ) => self.Scale(1.0 / value);
    public static HeptagonalPrism operator +( HeptagonalPrism self, float                                            value ) => self.Grow(value);
    public static HeptagonalPrism operator -( HeptagonalPrism self, float                                            value ) => self.Grow(-value);
    public static HeptagonalPrism operator *( HeptagonalPrism self, float                                            value ) => self.Scale(value);
    public static HeptagonalPrism operator /( HeptagonalPrism self, float                                            value ) => self.Scale(1.0 / value);
    public static HeptagonalPrism operator +( HeptagonalPrism self, double                                           value ) => self.Grow(value);
    public static HeptagonalPrism operator -( HeptagonalPrism self, double                                           value ) => self.Grow(-value);
    public static HeptagonalPrism operator *( HeptagonalPrism self, double                                           value ) => self.Scale(value);
    public static HeptagonalPrism operator /( HeptagonalPrism self, double                                           value ) => self.Scale(1.0 / value);
}
