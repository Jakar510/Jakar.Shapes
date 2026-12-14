// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes;


/// <summary> A regular tetrahedron: four equilateral triangle faces. </summary>
[DefaultValue(nameof(Zero))]
[JsonModel]
public readonly partial struct RegularTetrahedron( ReadOnlyPoint3D center, double circumradius, Rotation3D rotation ) : IRegularPolyhedron<RegularTetrahedron>
{
    public const int FACES    = 4;
    public const int VERTICES = 4;
    public const int EDGES    = 6;


    public static readonly RegularTetrahedron Invalid = new(ReadOnlyPoint3D.Invalid, double.NaN, Rotation3D.Zero);
    public static readonly RegularTetrahedron Zero    = new(ReadOnlyPoint3D.Zero, 0, Rotation3D.Zero);
    public static readonly RegularTetrahedron One     = new(ReadOnlyPoint3D.Zero, 1, Rotation3D.Zero);

    public readonly ReadOnlyPoint3D Center       = center;
    public readonly double          Circumradius = circumradius;
    public readonly Rotation3D      Rotation     = rotation;


    static ref readonly RegularTetrahedron IShape3D<RegularTetrahedron>.Zero    => ref Zero;
    static ref readonly RegularTetrahedron IShape3D<RegularTetrahedron>.One     => ref One;
    static ref readonly RegularTetrahedron IShape3D<RegularTetrahedron>.Invalid => ref Invalid;
    bool IValidator.IsValid => this.IsValid();
    static int IRegularPolyhedron<RegularTetrahedron>.FaceCount   => FACES;
    static int IRegularPolyhedron<RegularTetrahedron>.VertexCount => VERTICES;
    static int IRegularPolyhedron<RegularTetrahedron>.EdgeCount   => EDGES;
    static ReadOnlySpan<ReadOnlyPoint3D> IRegularPolyhedron<RegularTetrahedron>.UnitVertices => UnitPolyhedra.Tetrahedron;
    ReadOnlyPoint3D IShapeLocation3D.Location => Center;
    double IShapeLocation3D.X => Center.X;
    double IShapeLocation3D.Y => Center.Y;
    double IShapeLocation3D.Z => Center.Z;
    ReadOnlyPoint3D IRegularPolyhedron<RegularTetrahedron>.Center       => Center;
    double IRegularPolyhedron<RegularTetrahedron>.Circumradius => Circumradius;
    Rotation3D IRegularPolyhedron<RegularTetrahedron>.Rotation     => Rotation;


    public RegularTetrahedron( ReadOnlyPoint3D center, double circumradius ) : this(center, circumradius, Rotation3D.Zero) { }


    public static implicit operator RegularTetrahedron( double circumradius ) => new(ReadOnlyPoint3D.Zero, circumradius, Rotation3D.Zero);
    public static implicit operator RegularTetrahedron( int    circumradius ) => new(ReadOnlyPoint3D.Zero, circumradius, Rotation3D.Zero);


    [Pure] public static RegularTetrahedron Create( in ReadOnlyPoint3D center, double circumradius, Rotation3D rotation ) => new(center, circumradius, rotation);
    [Pure] public static RegularTetrahedron Create( in ReadOnlyPoint3D center, double circumradius )                      => new(center, circumradius, Rotation3D.Zero);

    /// <summary> Builds the solid from the length of one edge rather than the circumradius. </summary>
    [Pure] public static RegularTetrahedron FromEdgeLength( in ReadOnlyPoint3D center, double edgeLength, Rotation3D rotation = default ) => new(center, edgeLength / RegularPolyhedra.UnitEdgeLength<RegularTetrahedron>(), rotation);


    public int CompareTo( RegularTetrahedron other )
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

        return other is RegularTetrahedron x
                   ? CompareTo(x)
                   : throw new ExpectedValueTypeException(other, typeof(RegularTetrahedron));
    }
    public bool   Equals( RegularTetrahedron other ) => Center.Equals(other.Center) && Circumradius.Equals(other.Circumradius) && Rotation.Equals(other.Rotation);
    public override bool   Equals( object? other ) => other is RegularTetrahedron x && Equals(x);
    public override int    GetHashCode()           => HashCode.Combine(Center, Circumradius, Rotation);
    public override string ToString()              => ToString(null, null);
    public string ToString( string? format, IFormatProvider? formatProvider ) => Shapes3D.Describe(this, format, $"{nameof(RegularTetrahedron)}<{nameof(Center)}: {Center}, {nameof(Circumradius)}: {Circumradius}, {nameof(Rotation)}: {Rotation}>");


    public static bool operator ==( RegularTetrahedron? left, RegularTetrahedron? right ) => Nullable.Equals(left, right);
    public static bool operator ==( RegularTetrahedron  left, RegularTetrahedron  right ) => EqualityComparer<RegularTetrahedron>.Default.Equals(left, right);
    public static bool operator !=( RegularTetrahedron? left, RegularTetrahedron? right ) => !Nullable.Equals(left, right);
    public static bool operator !=( RegularTetrahedron  left, RegularTetrahedron  right ) => !EqualityComparer<RegularTetrahedron>.Default.Equals(left, right);
    public static bool operator >( RegularTetrahedron  left, RegularTetrahedron  right ) => Comparer<RegularTetrahedron>.Default.Compare(left, right) > 0;
    public static bool operator >=( RegularTetrahedron  left, RegularTetrahedron  right ) => Comparer<RegularTetrahedron>.Default.Compare(left, right) >= 0;
    public static bool operator <( RegularTetrahedron  left, RegularTetrahedron  right ) => Comparer<RegularTetrahedron>.Default.Compare(left, right) < 0;
    public static bool operator <=( RegularTetrahedron  left, RegularTetrahedron  right ) => Comparer<RegularTetrahedron>.Default.Compare(left, right) <= 0;

    public static RegularTetrahedron operator +( RegularTetrahedron self, (int xOffset, int yOffset, int zOffset)          value ) => self.Translate(value.xOffset, value.yOffset, value.zOffset);
    public static RegularTetrahedron operator -( RegularTetrahedron self, (int xOffset, int yOffset, int zOffset)          value ) => self.Translate(-value.xOffset, -value.yOffset, -value.zOffset);
    public static RegularTetrahedron operator *( RegularTetrahedron self, (int xOffset, int yOffset, int zOffset)          value ) => self.MoveTo(self.Center * value);
    public static RegularTetrahedron operator /( RegularTetrahedron self, (int xOffset, int yOffset, int zOffset)          value ) => self.MoveTo(self.Center / value);
    public static RegularTetrahedron operator +( RegularTetrahedron self, (float xOffset, float yOffset, float zOffset)    value ) => self.Translate(value.xOffset, value.yOffset, value.zOffset);
    public static RegularTetrahedron operator -( RegularTetrahedron self, (float xOffset, float yOffset, float zOffset)    value ) => self.Translate(-value.xOffset, -value.yOffset, -value.zOffset);
    public static RegularTetrahedron operator *( RegularTetrahedron self, (float xOffset, float yOffset, float zOffset)    value ) => self.MoveTo(self.Center * value);
    public static RegularTetrahedron operator /( RegularTetrahedron self, (float xOffset, float yOffset, float zOffset)    value ) => self.MoveTo(self.Center / value);
    public static RegularTetrahedron operator +( RegularTetrahedron self, (double xOffset, double yOffset, double zOffset) value ) => self.Translate(value.xOffset, value.yOffset, value.zOffset);
    public static RegularTetrahedron operator -( RegularTetrahedron self, (double xOffset, double yOffset, double zOffset) value ) => self.Translate(-value.xOffset, -value.yOffset, -value.zOffset);
    public static RegularTetrahedron operator *( RegularTetrahedron self, (double xOffset, double yOffset, double zOffset) value ) => self.MoveTo(self.Center * value);
    public static RegularTetrahedron operator /( RegularTetrahedron self, (double xOffset, double yOffset, double zOffset) value ) => self.MoveTo(self.Center / value);
    public static RegularTetrahedron operator +( RegularTetrahedron self, int                                              value ) => self.Grow(value);
    public static RegularTetrahedron operator -( RegularTetrahedron self, int                                              value ) => self.Grow(-value);
    public static RegularTetrahedron operator *( RegularTetrahedron self, int                                              value ) => self.Scale(value);
    public static RegularTetrahedron operator /( RegularTetrahedron self, int                                              value ) => self.Scale(1.0 / value);
    public static RegularTetrahedron operator +( RegularTetrahedron self, float                                            value ) => self.Grow(value);
    public static RegularTetrahedron operator -( RegularTetrahedron self, float                                            value ) => self.Grow(-value);
    public static RegularTetrahedron operator *( RegularTetrahedron self, float                                            value ) => self.Scale(value);
    public static RegularTetrahedron operator /( RegularTetrahedron self, float                                            value ) => self.Scale(1.0 / value);
    public static RegularTetrahedron operator +( RegularTetrahedron self, double                                           value ) => self.Grow(value);
    public static RegularTetrahedron operator -( RegularTetrahedron self, double                                           value ) => self.Grow(-value);
    public static RegularTetrahedron operator *( RegularTetrahedron self, double                                           value ) => self.Scale(value);
    public static RegularTetrahedron operator /( RegularTetrahedron self, double                                           value ) => self.Scale(1.0 / value);
}
