// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes;


/// <summary> A regular hexahedron (a cube described by centre and circumradius): six square faces. For a cube given by its corners, see <see cref="Cube"/>. </summary>
[DefaultValue(nameof(Zero))]
[JsonModel]
public readonly partial struct RegularHexahedron( ReadOnlyPoint3D center, double circumradius, Rotation3D rotation ) : IRegularPolyhedron<RegularHexahedron>
{
    public const int FACES    = 6;
    public const int VERTICES = 8;
    public const int EDGES    = 12;


    public static readonly RegularHexahedron Invalid = new(ReadOnlyPoint3D.Invalid, double.NaN, Rotation3D.Zero);
    public static readonly RegularHexahedron Zero    = new(ReadOnlyPoint3D.Zero, 0, Rotation3D.Zero);
    public static readonly RegularHexahedron One     = new(ReadOnlyPoint3D.Zero, 1, Rotation3D.Zero);

    public readonly ReadOnlyPoint3D Center       = center;
    public readonly double          Circumradius = circumradius;
    public readonly Rotation3D      Rotation     = rotation;


    static ref readonly RegularHexahedron IShape3D<RegularHexahedron>.Zero    => ref Zero;
    static ref readonly RegularHexahedron IShape3D<RegularHexahedron>.One     => ref One;
    static ref readonly RegularHexahedron IShape3D<RegularHexahedron>.Invalid => ref Invalid;
    bool IValidator.IsValid => this.IsValid();
    static int IRegularPolyhedron<RegularHexahedron>.FaceCount   => FACES;
    static int IRegularPolyhedron<RegularHexahedron>.VertexCount => VERTICES;
    static int IRegularPolyhedron<RegularHexahedron>.EdgeCount   => EDGES;
    static ReadOnlySpan<ReadOnlyPoint3D> IRegularPolyhedron<RegularHexahedron>.UnitVertices => UnitPolyhedra.Hexahedron;
    ReadOnlyPoint3D IShapeLocation3D.Location => Center;
    double IShapeLocation3D.X => Center.X;
    double IShapeLocation3D.Y => Center.Y;
    double IShapeLocation3D.Z => Center.Z;
    ReadOnlyPoint3D IRegularPolyhedron<RegularHexahedron>.Center       => Center;
    double IRegularPolyhedron<RegularHexahedron>.Circumradius => Circumradius;
    Rotation3D IRegularPolyhedron<RegularHexahedron>.Rotation     => Rotation;


    public RegularHexahedron( ReadOnlyPoint3D center, double circumradius ) : this(center, circumradius, Rotation3D.Zero) { }


    public static implicit operator RegularHexahedron( double circumradius ) => new(ReadOnlyPoint3D.Zero, circumradius, Rotation3D.Zero);
    public static implicit operator RegularHexahedron( int    circumradius ) => new(ReadOnlyPoint3D.Zero, circumradius, Rotation3D.Zero);


    [Pure] public static RegularHexahedron Create( in ReadOnlyPoint3D center, double circumradius, Rotation3D rotation ) => new(center, circumradius, rotation);
    [Pure] public static RegularHexahedron Create( in ReadOnlyPoint3D center, double circumradius )                      => new(center, circumradius, Rotation3D.Zero);

    /// <summary> Builds the solid from the length of one edge rather than the circumradius. </summary>
    [Pure] public static RegularHexahedron FromEdgeLength( in ReadOnlyPoint3D center, double edgeLength, Rotation3D rotation = default ) => new(center, edgeLength / RegularPolyhedra.UnitEdgeLength<RegularHexahedron>(), rotation);


    public int CompareTo( RegularHexahedron other )
    {
        int c0 = Center.CompareTo(other.Center);
        if ( c0 != 0 ) { return c0; }

        int c1 = Circumradius.CompareTo(other.Circumradius);
        if ( c1 != 0 ) { return c1; }

        return Rotation.CompareTo(other.Rotation);
    }
    public int CompareTo( object? other )
    {
        if ( other is null ) { return 1; }

        return other is RegularHexahedron x
                   ? CompareTo(x)
                   : throw new ExpectedValueTypeException(other, typeof(RegularHexahedron));
    }
    public bool   Equals( RegularHexahedron other ) => Center.Equals(other.Center) && Circumradius.Equals(other.Circumradius) && Rotation.Equals(other.Rotation);
    public override bool   Equals( object? other ) => other is RegularHexahedron x && Equals(x);
    public override int    GetHashCode()           => HashCode.Combine(Center, Circumradius, Rotation);
    public override string ToString()              => ToString(null, null);
    public string ToString( string? format, IFormatProvider? formatProvider ) => Shapes3D.Describe(this, format, $"{nameof(RegularHexahedron)}<{nameof(Center)}: {Center}, {nameof(Circumradius)}: {Circumradius}, {nameof(Rotation)}: {Rotation}>");


    public static bool operator ==( RegularHexahedron? left, RegularHexahedron? right ) => Nullable.Equals(left, right);
    public static bool operator ==( RegularHexahedron  left, RegularHexahedron  right ) => EqualityComparer<RegularHexahedron>.Default.Equals(left, right);
    public static bool operator !=( RegularHexahedron? left, RegularHexahedron? right ) => !Nullable.Equals(left, right);
    public static bool operator !=( RegularHexahedron  left, RegularHexahedron  right ) => !EqualityComparer<RegularHexahedron>.Default.Equals(left, right);
    public static bool operator >( RegularHexahedron  left, RegularHexahedron  right ) => Comparer<RegularHexahedron>.Default.Compare(left, right) > 0;
    public static bool operator >=( RegularHexahedron  left, RegularHexahedron  right ) => Comparer<RegularHexahedron>.Default.Compare(left, right) >= 0;
    public static bool operator <( RegularHexahedron  left, RegularHexahedron  right ) => Comparer<RegularHexahedron>.Default.Compare(left, right) < 0;
    public static bool operator <=( RegularHexahedron  left, RegularHexahedron  right ) => Comparer<RegularHexahedron>.Default.Compare(left, right) <= 0;

    public static RegularHexahedron operator +( RegularHexahedron self, (int xOffset, int yOffset, int zOffset)          value ) => self.Translate(value.xOffset, value.yOffset, value.zOffset);
    public static RegularHexahedron operator -( RegularHexahedron self, (int xOffset, int yOffset, int zOffset)          value ) => self.Translate(-value.xOffset, -value.yOffset, -value.zOffset);
    public static RegularHexahedron operator *( RegularHexahedron self, (int xOffset, int yOffset, int zOffset)          value ) => self.MoveTo(self.Center * value);
    public static RegularHexahedron operator /( RegularHexahedron self, (int xOffset, int yOffset, int zOffset)          value ) => self.MoveTo(self.Center / value);
    public static RegularHexahedron operator +( RegularHexahedron self, (float xOffset, float yOffset, float zOffset)    value ) => self.Translate(value.xOffset, value.yOffset, value.zOffset);
    public static RegularHexahedron operator -( RegularHexahedron self, (float xOffset, float yOffset, float zOffset)    value ) => self.Translate(-value.xOffset, -value.yOffset, -value.zOffset);
    public static RegularHexahedron operator *( RegularHexahedron self, (float xOffset, float yOffset, float zOffset)    value ) => self.MoveTo(self.Center * value);
    public static RegularHexahedron operator /( RegularHexahedron self, (float xOffset, float yOffset, float zOffset)    value ) => self.MoveTo(self.Center / value);
    public static RegularHexahedron operator +( RegularHexahedron self, (double xOffset, double yOffset, double zOffset) value ) => self.Translate(value.xOffset, value.yOffset, value.zOffset);
    public static RegularHexahedron operator -( RegularHexahedron self, (double xOffset, double yOffset, double zOffset) value ) => self.Translate(-value.xOffset, -value.yOffset, -value.zOffset);
    public static RegularHexahedron operator *( RegularHexahedron self, (double xOffset, double yOffset, double zOffset) value ) => self.MoveTo(self.Center * value);
    public static RegularHexahedron operator /( RegularHexahedron self, (double xOffset, double yOffset, double zOffset) value ) => self.MoveTo(self.Center / value);
    public static RegularHexahedron operator +( RegularHexahedron self, int                                              value ) => self.Grow(value);
    public static RegularHexahedron operator -( RegularHexahedron self, int                                              value ) => self.Grow(-value);
    public static RegularHexahedron operator *( RegularHexahedron self, int                                              value ) => self.Scale(value);
    public static RegularHexahedron operator /( RegularHexahedron self, int                                              value ) => self.Scale(1.0 / value);
    public static RegularHexahedron operator +( RegularHexahedron self, float                                            value ) => self.Grow(value);
    public static RegularHexahedron operator -( RegularHexahedron self, float                                            value ) => self.Grow(-value);
    public static RegularHexahedron operator *( RegularHexahedron self, float                                            value ) => self.Scale(value);
    public static RegularHexahedron operator /( RegularHexahedron self, float                                            value ) => self.Scale(1.0 / value);
    public static RegularHexahedron operator +( RegularHexahedron self, double                                           value ) => self.Grow(value);
    public static RegularHexahedron operator -( RegularHexahedron self, double                                           value ) => self.Grow(-value);
    public static RegularHexahedron operator *( RegularHexahedron self, double                                           value ) => self.Scale(value);
    public static RegularHexahedron operator /( RegularHexahedron self, double                                           value ) => self.Scale(1.0 / value);
}
