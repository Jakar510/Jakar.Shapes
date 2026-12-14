// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes;


/// <summary> A right prism with regular hexagon ends: a <see cref="Hexagon"/> extruded along the Z axis. </summary>
[DefaultValue(nameof(Zero))]
[JsonModel]
public readonly partial struct HexagonalPrism( ReadOnlyPoint3D center, double circumradius, double height, Radians rotation ) : IRegularPrism<HexagonalPrism>
{
    /// <summary> Number of sides of each end, always 6. </summary>
    public const int SIDES = 6;


    public static readonly HexagonalPrism Invalid = new(ReadOnlyPoint3D.Invalid, double.NaN, double.NaN, Radians.Zero);
    public static readonly HexagonalPrism Zero    = new(ReadOnlyPoint3D.Zero, 0, 0, Radians.Zero);
    public static readonly HexagonalPrism One     = new(ReadOnlyPoint3D.Zero, 1, 1, Radians.Zero);

    public readonly ReadOnlyPoint3D Center       = center;
    public readonly double          Circumradius = circumradius;
    public readonly double          Height       = height;
    public readonly Radians         Rotation     = rotation;


    static ref readonly HexagonalPrism IShape3D<HexagonalPrism>.Zero    => ref Zero;
    static ref readonly HexagonalPrism IShape3D<HexagonalPrism>.One     => ref One;
    static ref readonly HexagonalPrism IShape3D<HexagonalPrism>.Invalid => ref Invalid;
    bool IValidator.IsValid => this.IsValid();
    static int IRegularPrism<HexagonalPrism>.SideCount => SIDES;
    ReadOnlyPoint3D IShapeLocation3D.Location => Center;
    double IShapeLocation3D.X => Center.X;
    double IShapeLocation3D.Y => Center.Y;
    double IShapeLocation3D.Z => Center.Z;
    ReadOnlyPoint3D IRegularPrism<HexagonalPrism>.Center       => Center;
    double IRegularPrism<HexagonalPrism>.Circumradius => Circumradius;
    double IRegularPrism<HexagonalPrism>.Height       => Height;
    Radians IRegularPrism<HexagonalPrism>.Rotation     => Rotation;

    /// <summary> One end of the prism as a 2D <see cref="Hexagon"/>, dropping Z. </summary>
    [JsonMember(Ignore = true)] public Hexagon Base => new(new ReadOnlyPoint(Center.X, Center.Y), Circumradius, Rotation);


    public HexagonalPrism( ReadOnlyPoint3D center, double circumradius, double height ) : this(center, circumradius, height, Radians.Zero) { }


    /// <summary> Extrudes <paramref name="polygon"/> by <paramref name="height"/>, centred on Z = <paramref name="z"/>. </summary>
    public HexagonalPrism( in Hexagon polygon, double height, double z = 0 ) : this(new ReadOnlyPoint3D(polygon.Center.X, polygon.Center.Y, z), polygon.Circumradius, height, polygon.Rotation) { }


    [Pure] public static HexagonalPrism Create( in ReadOnlyPoint3D center, double circumradius, double height, Radians rotation ) => new(center, circumradius, height, rotation);
    [Pure] public static HexagonalPrism Create( in ReadOnlyPoint3D center, double circumradius, double height )                   => new(center, circumradius, height, Radians.Zero);

    /// <summary> Builds the prism from the length of one side of an end rather than the circumradius. </summary>
    [Pure] public static HexagonalPrism FromSideLength( in ReadOnlyPoint3D center, double sideLength, double height ) => new(center, sideLength / ( 2 * Math.Sin(Math.PI / SIDES) ), height, Radians.Zero);


    public int CompareTo( HexagonalPrism other )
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

        return other is HexagonalPrism x
                   ? CompareTo(x)
                   : throw new ExpectedValueTypeException(other, typeof(HexagonalPrism));
    }
    public bool   Equals( HexagonalPrism other ) => Center.Equals(other.Center) && Circumradius.Equals(other.Circumradius) && Height.Equals(other.Height) && Rotation.Equals(other.Rotation);
    public override bool   Equals( object? other ) => other is HexagonalPrism x && Equals(x);
    public override int    GetHashCode()           => HashCode.Combine(Center, Circumradius, Height, Rotation);
    public override string ToString()              => ToString(null, null);
    public string ToString( string? format, IFormatProvider? formatProvider ) => Shapes3D.Describe(this, format, $"{nameof(HexagonalPrism)}<{nameof(Center)}: {Center}, {nameof(Circumradius)}: {Circumradius}, {nameof(Height)}: {Height}, {nameof(Rotation)}: {Rotation}>");


    public static bool operator ==( HexagonalPrism? left, HexagonalPrism? right ) => Nullable.Equals(left, right);
    public static bool operator ==( HexagonalPrism  left, HexagonalPrism  right ) => EqualityComparer<HexagonalPrism>.Default.Equals(left, right);
    public static bool operator !=( HexagonalPrism? left, HexagonalPrism? right ) => !Nullable.Equals(left, right);
    public static bool operator !=( HexagonalPrism  left, HexagonalPrism  right ) => !EqualityComparer<HexagonalPrism>.Default.Equals(left, right);
    public static bool operator >( HexagonalPrism  left, HexagonalPrism  right ) => Comparer<HexagonalPrism>.Default.Compare(left, right) > 0;
    public static bool operator >=( HexagonalPrism  left, HexagonalPrism  right ) => Comparer<HexagonalPrism>.Default.Compare(left, right) >= 0;
    public static bool operator <( HexagonalPrism  left, HexagonalPrism  right ) => Comparer<HexagonalPrism>.Default.Compare(left, right) < 0;
    public static bool operator <=( HexagonalPrism  left, HexagonalPrism  right ) => Comparer<HexagonalPrism>.Default.Compare(left, right) <= 0;

    public static HexagonalPrism operator +( HexagonalPrism self, (int xOffset, int yOffset, int zOffset)          value ) => self.Translate(value.xOffset, value.yOffset, value.zOffset);
    public static HexagonalPrism operator -( HexagonalPrism self, (int xOffset, int yOffset, int zOffset)          value ) => self.Translate(-value.xOffset, -value.yOffset, -value.zOffset);
    public static HexagonalPrism operator *( HexagonalPrism self, (int xOffset, int yOffset, int zOffset)          value ) => self.MoveTo(self.Center * value);
    public static HexagonalPrism operator /( HexagonalPrism self, (int xOffset, int yOffset, int zOffset)          value ) => self.MoveTo(self.Center / value);
    public static HexagonalPrism operator +( HexagonalPrism self, (float xOffset, float yOffset, float zOffset)    value ) => self.Translate(value.xOffset, value.yOffset, value.zOffset);
    public static HexagonalPrism operator -( HexagonalPrism self, (float xOffset, float yOffset, float zOffset)    value ) => self.Translate(-value.xOffset, -value.yOffset, -value.zOffset);
    public static HexagonalPrism operator *( HexagonalPrism self, (float xOffset, float yOffset, float zOffset)    value ) => self.MoveTo(self.Center * value);
    public static HexagonalPrism operator /( HexagonalPrism self, (float xOffset, float yOffset, float zOffset)    value ) => self.MoveTo(self.Center / value);
    public static HexagonalPrism operator +( HexagonalPrism self, (double xOffset, double yOffset, double zOffset) value ) => self.Translate(value.xOffset, value.yOffset, value.zOffset);
    public static HexagonalPrism operator -( HexagonalPrism self, (double xOffset, double yOffset, double zOffset) value ) => self.Translate(-value.xOffset, -value.yOffset, -value.zOffset);
    public static HexagonalPrism operator *( HexagonalPrism self, (double xOffset, double yOffset, double zOffset) value ) => self.MoveTo(self.Center * value);
    public static HexagonalPrism operator /( HexagonalPrism self, (double xOffset, double yOffset, double zOffset) value ) => self.MoveTo(self.Center / value);
    public static HexagonalPrism operator +( HexagonalPrism self, int                                              value ) => self.Grow(value);
    public static HexagonalPrism operator -( HexagonalPrism self, int                                              value ) => self.Grow(-value);
    public static HexagonalPrism operator *( HexagonalPrism self, int                                              value ) => self.Scale(value);
    public static HexagonalPrism operator /( HexagonalPrism self, int                                              value ) => self.Scale(1.0 / value);
    public static HexagonalPrism operator +( HexagonalPrism self, float                                            value ) => self.Grow(value);
    public static HexagonalPrism operator -( HexagonalPrism self, float                                            value ) => self.Grow(-value);
    public static HexagonalPrism operator *( HexagonalPrism self, float                                            value ) => self.Scale(value);
    public static HexagonalPrism operator /( HexagonalPrism self, float                                            value ) => self.Scale(1.0 / value);
    public static HexagonalPrism operator +( HexagonalPrism self, double                                           value ) => self.Grow(value);
    public static HexagonalPrism operator -( HexagonalPrism self, double                                           value ) => self.Grow(-value);
    public static HexagonalPrism operator *( HexagonalPrism self, double                                           value ) => self.Scale(value);
    public static HexagonalPrism operator /( HexagonalPrism self, double                                           value ) => self.Scale(1.0 / value);
}
