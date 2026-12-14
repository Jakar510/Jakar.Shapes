// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes;


/// <summary> A regular octahedron: eight equilateral triangle faces. </summary>
[DefaultValue(nameof(Zero))]
[JsonModel]
public readonly partial struct Octahedron( ReadOnlyPoint3D center, double circumradius, Rotation3D rotation ) : IRegularPolyhedron<Octahedron>
{
    public const int FACES    = 8;
    public const int VERTICES = 6;
    public const int EDGES    = 12;


    public static readonly Octahedron Invalid = new(ReadOnlyPoint3D.Invalid, double.NaN, Rotation3D.Zero);
    public static readonly Octahedron Zero    = new(ReadOnlyPoint3D.Zero, 0, Rotation3D.Zero);
    public static readonly Octahedron One     = new(ReadOnlyPoint3D.Zero, 1, Rotation3D.Zero);

    public readonly ReadOnlyPoint3D Center       = center;
    public readonly double          Circumradius = circumradius;
    public readonly Rotation3D      Rotation     = rotation;


    static ref readonly Octahedron IShape3D<Octahedron>.Zero    => ref Zero;
    static ref readonly Octahedron IShape3D<Octahedron>.One     => ref One;
    static ref readonly Octahedron IShape3D<Octahedron>.Invalid => ref Invalid;
    bool IValidator.IsValid => this.IsValid();
    static int IRegularPolyhedron<Octahedron>.FaceCount   => FACES;
    static int IRegularPolyhedron<Octahedron>.VertexCount => VERTICES;
    static int IRegularPolyhedron<Octahedron>.EdgeCount   => EDGES;
    static ReadOnlySpan<ReadOnlyPoint3D> IRegularPolyhedron<Octahedron>.UnitVertices => UnitPolyhedra.Octahedron;
    ReadOnlyPoint3D IShapeLocation3D.Location => Center;
    double IShapeLocation3D.X => Center.X;
    double IShapeLocation3D.Y => Center.Y;
    double IShapeLocation3D.Z => Center.Z;
    ReadOnlyPoint3D IRegularPolyhedron<Octahedron>.Center       => Center;
    double IRegularPolyhedron<Octahedron>.Circumradius => Circumradius;
    Rotation3D IRegularPolyhedron<Octahedron>.Rotation     => Rotation;


    public Octahedron( ReadOnlyPoint3D center, double circumradius ) : this(center, circumradius, Rotation3D.Zero) { }


    public static implicit operator Octahedron( double circumradius ) => new(ReadOnlyPoint3D.Zero, circumradius, Rotation3D.Zero);
    public static implicit operator Octahedron( int    circumradius ) => new(ReadOnlyPoint3D.Zero, circumradius, Rotation3D.Zero);


    [Pure] public static Octahedron Create( in ReadOnlyPoint3D center, double circumradius, Rotation3D rotation ) => new(center, circumradius, rotation);
    [Pure] public static Octahedron Create( in ReadOnlyPoint3D center, double circumradius )                      => new(center, circumradius, Rotation3D.Zero);

    /// <summary> Builds the solid from the length of one edge rather than the circumradius. </summary>
    [Pure] public static Octahedron FromEdgeLength( in ReadOnlyPoint3D center, double edgeLength, Rotation3D rotation = default ) => new(center, edgeLength / RegularPolyhedra.UnitEdgeLength<Octahedron>(), rotation);


    public int CompareTo( Octahedron other )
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

        return other is Octahedron x
                   ? CompareTo(x)
                   : throw new ExpectedValueTypeException(other, typeof(Octahedron));
    }
    public bool   Equals( Octahedron other ) => Center.Equals(other.Center) && Circumradius.Equals(other.Circumradius) && Rotation.Equals(other.Rotation);
    public override bool   Equals( object? other ) => other is Octahedron x && Equals(x);
    public override int    GetHashCode()           => HashCode.Combine(Center, Circumradius, Rotation);
    public override string ToString()              => ToString(null, null);
    public string ToString( string? format, IFormatProvider? formatProvider ) => Shapes3D.Describe(this, format, $"{nameof(Octahedron)}<{nameof(Center)}: {Center}, {nameof(Circumradius)}: {Circumradius}, {nameof(Rotation)}: {Rotation}>");


    public static bool operator ==( Octahedron? left, Octahedron? right ) => Nullable.Equals(left, right);
    public static bool operator ==( Octahedron  left, Octahedron  right ) => EqualityComparer<Octahedron>.Default.Equals(left, right);
    public static bool operator !=( Octahedron? left, Octahedron? right ) => !Nullable.Equals(left, right);
    public static bool operator !=( Octahedron  left, Octahedron  right ) => !EqualityComparer<Octahedron>.Default.Equals(left, right);
    public static bool operator >( Octahedron  left, Octahedron  right ) => Comparer<Octahedron>.Default.Compare(left, right) > 0;
    public static bool operator >=( Octahedron  left, Octahedron  right ) => Comparer<Octahedron>.Default.Compare(left, right) >= 0;
    public static bool operator <( Octahedron  left, Octahedron  right ) => Comparer<Octahedron>.Default.Compare(left, right) < 0;
    public static bool operator <=( Octahedron  left, Octahedron  right ) => Comparer<Octahedron>.Default.Compare(left, right) <= 0;

    public static Octahedron operator +( Octahedron self, (int xOffset, int yOffset, int zOffset)          value ) => self.Translate(value.xOffset, value.yOffset, value.zOffset);
    public static Octahedron operator -( Octahedron self, (int xOffset, int yOffset, int zOffset)          value ) => self.Translate(-value.xOffset, -value.yOffset, -value.zOffset);
    public static Octahedron operator *( Octahedron self, (int xOffset, int yOffset, int zOffset)          value ) => self.MoveTo(self.Center * value);
    public static Octahedron operator /( Octahedron self, (int xOffset, int yOffset, int zOffset)          value ) => self.MoveTo(self.Center / value);
    public static Octahedron operator +( Octahedron self, (float xOffset, float yOffset, float zOffset)    value ) => self.Translate(value.xOffset, value.yOffset, value.zOffset);
    public static Octahedron operator -( Octahedron self, (float xOffset, float yOffset, float zOffset)    value ) => self.Translate(-value.xOffset, -value.yOffset, -value.zOffset);
    public static Octahedron operator *( Octahedron self, (float xOffset, float yOffset, float zOffset)    value ) => self.MoveTo(self.Center * value);
    public static Octahedron operator /( Octahedron self, (float xOffset, float yOffset, float zOffset)    value ) => self.MoveTo(self.Center / value);
    public static Octahedron operator +( Octahedron self, (double xOffset, double yOffset, double zOffset) value ) => self.Translate(value.xOffset, value.yOffset, value.zOffset);
    public static Octahedron operator -( Octahedron self, (double xOffset, double yOffset, double zOffset) value ) => self.Translate(-value.xOffset, -value.yOffset, -value.zOffset);
    public static Octahedron operator *( Octahedron self, (double xOffset, double yOffset, double zOffset) value ) => self.MoveTo(self.Center * value);
    public static Octahedron operator /( Octahedron self, (double xOffset, double yOffset, double zOffset) value ) => self.MoveTo(self.Center / value);
    public static Octahedron operator +( Octahedron self, int                                              value ) => self.Grow(value);
    public static Octahedron operator -( Octahedron self, int                                              value ) => self.Grow(-value);
    public static Octahedron operator *( Octahedron self, int                                              value ) => self.Scale(value);
    public static Octahedron operator /( Octahedron self, int                                              value ) => self.Scale(1.0 / value);
    public static Octahedron operator +( Octahedron self, float                                            value ) => self.Grow(value);
    public static Octahedron operator -( Octahedron self, float                                            value ) => self.Grow(-value);
    public static Octahedron operator *( Octahedron self, float                                            value ) => self.Scale(value);
    public static Octahedron operator /( Octahedron self, float                                            value ) => self.Scale(1.0 / value);
    public static Octahedron operator +( Octahedron self, double                                           value ) => self.Grow(value);
    public static Octahedron operator -( Octahedron self, double                                           value ) => self.Grow(-value);
    public static Octahedron operator *( Octahedron self, double                                           value ) => self.Scale(value);
    public static Octahedron operator /( Octahedron self, double                                           value ) => self.Scale(1.0 / value);
}
