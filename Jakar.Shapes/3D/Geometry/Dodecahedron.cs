// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes;


/// <summary> A regular dodecahedron: twelve regular pentagon faces. </summary>
[DefaultValue(nameof(Zero))]
[JsonModel]
public readonly partial struct Dodecahedron( ReadOnlyPoint3D center, double circumradius, Rotation3D rotation ) : IRegularPolyhedron<Dodecahedron>
{
    public const int FACES    = 12;
    public const int VERTICES = 20;
    public const int EDGES    = 30;


    public static readonly Dodecahedron Invalid = new(ReadOnlyPoint3D.Invalid, double.NaN, Rotation3D.Zero);
    public static readonly Dodecahedron Zero    = new(ReadOnlyPoint3D.Zero, 0, Rotation3D.Zero);
    public static readonly Dodecahedron One     = new(ReadOnlyPoint3D.Zero, 1, Rotation3D.Zero);

    public readonly ReadOnlyPoint3D Center       = center;
    public readonly double          Circumradius = circumradius;
    public readonly Rotation3D      Rotation     = rotation;


    static ref readonly Dodecahedron IShape3D<Dodecahedron>.Zero    => ref Zero;
    static ref readonly Dodecahedron IShape3D<Dodecahedron>.One     => ref One;
    static ref readonly Dodecahedron IShape3D<Dodecahedron>.Invalid => ref Invalid;
    bool IValidator.IsValid => this.IsValid();
    static int IRegularPolyhedron<Dodecahedron>.FaceCount   => FACES;
    static int IRegularPolyhedron<Dodecahedron>.VertexCount => VERTICES;
    static int IRegularPolyhedron<Dodecahedron>.EdgeCount   => EDGES;
    static ReadOnlySpan<ReadOnlyPoint3D> IRegularPolyhedron<Dodecahedron>.UnitVertices => UnitPolyhedra.Dodecahedron;
    ReadOnlyPoint3D IShapeLocation3D.Location => Center;
    double IShapeLocation3D.X => Center.X;
    double IShapeLocation3D.Y => Center.Y;
    double IShapeLocation3D.Z => Center.Z;
    ReadOnlyPoint3D IRegularPolyhedron<Dodecahedron>.Center       => Center;
    double IRegularPolyhedron<Dodecahedron>.Circumradius => Circumradius;
    Rotation3D IRegularPolyhedron<Dodecahedron>.Rotation     => Rotation;


    public Dodecahedron( ReadOnlyPoint3D center, double circumradius ) : this(center, circumradius, Rotation3D.Zero) { }


    public static implicit operator Dodecahedron( double circumradius ) => new(ReadOnlyPoint3D.Zero, circumradius, Rotation3D.Zero);
    public static implicit operator Dodecahedron( int    circumradius ) => new(ReadOnlyPoint3D.Zero, circumradius, Rotation3D.Zero);


    [Pure] public static Dodecahedron Create( in ReadOnlyPoint3D center, double circumradius, Rotation3D rotation ) => new(center, circumradius, rotation);
    [Pure] public static Dodecahedron Create( in ReadOnlyPoint3D center, double circumradius )                      => new(center, circumradius, Rotation3D.Zero);

    /// <summary> Builds the solid from the length of one edge rather than the circumradius. </summary>
    [Pure] public static Dodecahedron FromEdgeLength( in ReadOnlyPoint3D center, double edgeLength, Rotation3D rotation = default ) => new(center, edgeLength / RegularPolyhedra.UnitEdgeLength<Dodecahedron>(), rotation);


    public int CompareTo( Dodecahedron other )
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

        return other is Dodecahedron x
                   ? CompareTo(x)
                   : throw new ExpectedValueTypeException(other, typeof(Dodecahedron));
    }
    public bool   Equals( Dodecahedron other ) => Center.Equals(other.Center) && Circumradius.Equals(other.Circumradius) && Rotation.Equals(other.Rotation);
    public override bool   Equals( object? other ) => other is Dodecahedron x && Equals(x);
    public override int    GetHashCode()           => HashCode.Combine(Center, Circumradius, Rotation);
    public override string ToString()              => ToString(null, null);
    public string ToString( string? format, IFormatProvider? formatProvider ) => Shapes3D.Describe(this, format, $"{nameof(Dodecahedron)}<{nameof(Center)}: {Center}, {nameof(Circumradius)}: {Circumradius}, {nameof(Rotation)}: {Rotation}>");


    public static bool operator ==( Dodecahedron? left, Dodecahedron? right ) => Nullable.Equals(left, right);
    public static bool operator ==( Dodecahedron  left, Dodecahedron  right ) => EqualityComparer<Dodecahedron>.Default.Equals(left, right);
    public static bool operator !=( Dodecahedron? left, Dodecahedron? right ) => !Nullable.Equals(left, right);
    public static bool operator !=( Dodecahedron  left, Dodecahedron  right ) => !EqualityComparer<Dodecahedron>.Default.Equals(left, right);
    public static bool operator >( Dodecahedron  left, Dodecahedron  right ) => Comparer<Dodecahedron>.Default.Compare(left, right) > 0;
    public static bool operator >=( Dodecahedron  left, Dodecahedron  right ) => Comparer<Dodecahedron>.Default.Compare(left, right) >= 0;
    public static bool operator <( Dodecahedron  left, Dodecahedron  right ) => Comparer<Dodecahedron>.Default.Compare(left, right) < 0;
    public static bool operator <=( Dodecahedron  left, Dodecahedron  right ) => Comparer<Dodecahedron>.Default.Compare(left, right) <= 0;

    public static Dodecahedron operator +( Dodecahedron self, (int xOffset, int yOffset, int zOffset)          value ) => self.Translate(value.xOffset, value.yOffset, value.zOffset);
    public static Dodecahedron operator -( Dodecahedron self, (int xOffset, int yOffset, int zOffset)          value ) => self.Translate(-value.xOffset, -value.yOffset, -value.zOffset);
    public static Dodecahedron operator *( Dodecahedron self, (int xOffset, int yOffset, int zOffset)          value ) => self.MoveTo(self.Center * value);
    public static Dodecahedron operator /( Dodecahedron self, (int xOffset, int yOffset, int zOffset)          value ) => self.MoveTo(self.Center / value);
    public static Dodecahedron operator +( Dodecahedron self, (float xOffset, float yOffset, float zOffset)    value ) => self.Translate(value.xOffset, value.yOffset, value.zOffset);
    public static Dodecahedron operator -( Dodecahedron self, (float xOffset, float yOffset, float zOffset)    value ) => self.Translate(-value.xOffset, -value.yOffset, -value.zOffset);
    public static Dodecahedron operator *( Dodecahedron self, (float xOffset, float yOffset, float zOffset)    value ) => self.MoveTo(self.Center * value);
    public static Dodecahedron operator /( Dodecahedron self, (float xOffset, float yOffset, float zOffset)    value ) => self.MoveTo(self.Center / value);
    public static Dodecahedron operator +( Dodecahedron self, (double xOffset, double yOffset, double zOffset) value ) => self.Translate(value.xOffset, value.yOffset, value.zOffset);
    public static Dodecahedron operator -( Dodecahedron self, (double xOffset, double yOffset, double zOffset) value ) => self.Translate(-value.xOffset, -value.yOffset, -value.zOffset);
    public static Dodecahedron operator *( Dodecahedron self, (double xOffset, double yOffset, double zOffset) value ) => self.MoveTo(self.Center * value);
    public static Dodecahedron operator /( Dodecahedron self, (double xOffset, double yOffset, double zOffset) value ) => self.MoveTo(self.Center / value);
    public static Dodecahedron operator +( Dodecahedron self, int                                              value ) => self.Grow(value);
    public static Dodecahedron operator -( Dodecahedron self, int                                              value ) => self.Grow(-value);
    public static Dodecahedron operator *( Dodecahedron self, int                                              value ) => self.Scale(value);
    public static Dodecahedron operator /( Dodecahedron self, int                                              value ) => self.Scale(1.0 / value);
    public static Dodecahedron operator +( Dodecahedron self, float                                            value ) => self.Grow(value);
    public static Dodecahedron operator -( Dodecahedron self, float                                            value ) => self.Grow(-value);
    public static Dodecahedron operator *( Dodecahedron self, float                                            value ) => self.Scale(value);
    public static Dodecahedron operator /( Dodecahedron self, float                                            value ) => self.Scale(1.0 / value);
    public static Dodecahedron operator +( Dodecahedron self, double                                           value ) => self.Grow(value);
    public static Dodecahedron operator -( Dodecahedron self, double                                           value ) => self.Grow(-value);
    public static Dodecahedron operator *( Dodecahedron self, double                                           value ) => self.Scale(value);
    public static Dodecahedron operator /( Dodecahedron self, double                                           value ) => self.Scale(1.0 / value);
}
