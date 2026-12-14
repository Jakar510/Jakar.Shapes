// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes;


/// <summary> A regular icosahedron: twenty equilateral triangle faces. </summary>
[DefaultValue(nameof(Zero))]
[JsonModel]
public readonly partial struct Icosahedron( ReadOnlyPoint3D center, double circumradius, Rotation3D rotation ) : IRegularPolyhedron<Icosahedron>
{
    public const int FACES    = 20;
    public const int VERTICES = 12;
    public const int EDGES    = 30;


    public static readonly Icosahedron Invalid = new(ReadOnlyPoint3D.Invalid, double.NaN, Rotation3D.Zero);
    public static readonly Icosahedron Zero    = new(ReadOnlyPoint3D.Zero, 0, Rotation3D.Zero);
    public static readonly Icosahedron One     = new(ReadOnlyPoint3D.Zero, 1, Rotation3D.Zero);

    public readonly ReadOnlyPoint3D Center       = center;
    public readonly double          Circumradius = circumradius;
    public readonly Rotation3D      Rotation     = rotation;


    static ref readonly Icosahedron IShape3D<Icosahedron>.Zero    => ref Zero;
    static ref readonly Icosahedron IShape3D<Icosahedron>.One     => ref One;
    static ref readonly Icosahedron IShape3D<Icosahedron>.Invalid => ref Invalid;
    bool IValidator.IsValid => this.IsValid();
    static int IRegularPolyhedron<Icosahedron>.FaceCount   => FACES;
    static int IRegularPolyhedron<Icosahedron>.VertexCount => VERTICES;
    static int IRegularPolyhedron<Icosahedron>.EdgeCount   => EDGES;
    static ReadOnlySpan<ReadOnlyPoint3D> IRegularPolyhedron<Icosahedron>.UnitVertices => UnitPolyhedra.Icosahedron;
    ReadOnlyPoint3D IShapeLocation3D.Location => Center;
    double IShapeLocation3D.X => Center.X;
    double IShapeLocation3D.Y => Center.Y;
    double IShapeLocation3D.Z => Center.Z;
    ReadOnlyPoint3D IRegularPolyhedron<Icosahedron>.Center       => Center;
    double IRegularPolyhedron<Icosahedron>.Circumradius => Circumradius;
    Rotation3D IRegularPolyhedron<Icosahedron>.Rotation     => Rotation;


    public Icosahedron( ReadOnlyPoint3D center, double circumradius ) : this(center, circumradius, Rotation3D.Zero) { }


    public static implicit operator Icosahedron( double circumradius ) => new(ReadOnlyPoint3D.Zero, circumradius, Rotation3D.Zero);
    public static implicit operator Icosahedron( int    circumradius ) => new(ReadOnlyPoint3D.Zero, circumradius, Rotation3D.Zero);


    [Pure] public static Icosahedron Create( in ReadOnlyPoint3D center, double circumradius, Rotation3D rotation ) => new(center, circumradius, rotation);
    [Pure] public static Icosahedron Create( in ReadOnlyPoint3D center, double circumradius )                      => new(center, circumradius, Rotation3D.Zero);

    /// <summary> Builds the solid from the length of one edge rather than the circumradius. </summary>
    [Pure] public static Icosahedron FromEdgeLength( in ReadOnlyPoint3D center, double edgeLength, Rotation3D rotation = default ) => new(center, edgeLength / RegularPolyhedra.UnitEdgeLength<Icosahedron>(), rotation);


    public int CompareTo( Icosahedron other )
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

        return other is Icosahedron x
                   ? CompareTo(x)
                   : throw new ExpectedValueTypeException(other, typeof(Icosahedron));
    }
    public bool   Equals( Icosahedron other ) => Center.Equals(other.Center) && Circumradius.Equals(other.Circumradius) && Rotation.Equals(other.Rotation);
    public override bool   Equals( object? other ) => other is Icosahedron x && Equals(x);
    public override int    GetHashCode()           => HashCode.Combine(Center, Circumradius, Rotation);
    public override string ToString()              => ToString(null, null);
    public string ToString( string? format, IFormatProvider? formatProvider ) => Shapes3D.Describe(this, format, $"{nameof(Icosahedron)}<{nameof(Center)}: {Center}, {nameof(Circumradius)}: {Circumradius}, {nameof(Rotation)}: {Rotation}>");


    public static bool operator ==( Icosahedron? left, Icosahedron? right ) => Nullable.Equals(left, right);
    public static bool operator ==( Icosahedron  left, Icosahedron  right ) => EqualityComparer<Icosahedron>.Default.Equals(left, right);
    public static bool operator !=( Icosahedron? left, Icosahedron? right ) => !Nullable.Equals(left, right);
    public static bool operator !=( Icosahedron  left, Icosahedron  right ) => !EqualityComparer<Icosahedron>.Default.Equals(left, right);
    public static bool operator >( Icosahedron  left, Icosahedron  right ) => Comparer<Icosahedron>.Default.Compare(left, right) > 0;
    public static bool operator >=( Icosahedron  left, Icosahedron  right ) => Comparer<Icosahedron>.Default.Compare(left, right) >= 0;
    public static bool operator <( Icosahedron  left, Icosahedron  right ) => Comparer<Icosahedron>.Default.Compare(left, right) < 0;
    public static bool operator <=( Icosahedron  left, Icosahedron  right ) => Comparer<Icosahedron>.Default.Compare(left, right) <= 0;

    public static Icosahedron operator +( Icosahedron self, (int xOffset, int yOffset, int zOffset)          value ) => self.Translate(value.xOffset, value.yOffset, value.zOffset);
    public static Icosahedron operator -( Icosahedron self, (int xOffset, int yOffset, int zOffset)          value ) => self.Translate(-value.xOffset, -value.yOffset, -value.zOffset);
    public static Icosahedron operator *( Icosahedron self, (int xOffset, int yOffset, int zOffset)          value ) => self.MoveTo(self.Center * value);
    public static Icosahedron operator /( Icosahedron self, (int xOffset, int yOffset, int zOffset)          value ) => self.MoveTo(self.Center / value);
    public static Icosahedron operator +( Icosahedron self, (float xOffset, float yOffset, float zOffset)    value ) => self.Translate(value.xOffset, value.yOffset, value.zOffset);
    public static Icosahedron operator -( Icosahedron self, (float xOffset, float yOffset, float zOffset)    value ) => self.Translate(-value.xOffset, -value.yOffset, -value.zOffset);
    public static Icosahedron operator *( Icosahedron self, (float xOffset, float yOffset, float zOffset)    value ) => self.MoveTo(self.Center * value);
    public static Icosahedron operator /( Icosahedron self, (float xOffset, float yOffset, float zOffset)    value ) => self.MoveTo(self.Center / value);
    public static Icosahedron operator +( Icosahedron self, (double xOffset, double yOffset, double zOffset) value ) => self.Translate(value.xOffset, value.yOffset, value.zOffset);
    public static Icosahedron operator -( Icosahedron self, (double xOffset, double yOffset, double zOffset) value ) => self.Translate(-value.xOffset, -value.yOffset, -value.zOffset);
    public static Icosahedron operator *( Icosahedron self, (double xOffset, double yOffset, double zOffset) value ) => self.MoveTo(self.Center * value);
    public static Icosahedron operator /( Icosahedron self, (double xOffset, double yOffset, double zOffset) value ) => self.MoveTo(self.Center / value);
    public static Icosahedron operator +( Icosahedron self, int                                              value ) => self.Grow(value);
    public static Icosahedron operator -( Icosahedron self, int                                              value ) => self.Grow(-value);
    public static Icosahedron operator *( Icosahedron self, int                                              value ) => self.Scale(value);
    public static Icosahedron operator /( Icosahedron self, int                                              value ) => self.Scale(1.0 / value);
    public static Icosahedron operator +( Icosahedron self, float                                            value ) => self.Grow(value);
    public static Icosahedron operator -( Icosahedron self, float                                            value ) => self.Grow(-value);
    public static Icosahedron operator *( Icosahedron self, float                                            value ) => self.Scale(value);
    public static Icosahedron operator /( Icosahedron self, float                                            value ) => self.Scale(1.0 / value);
    public static Icosahedron operator +( Icosahedron self, double                                           value ) => self.Grow(value);
    public static Icosahedron operator -( Icosahedron self, double                                           value ) => self.Grow(-value);
    public static Icosahedron operator *( Icosahedron self, double                                           value ) => self.Scale(value);
    public static Icosahedron operator /( Icosahedron self, double                                           value ) => self.Scale(1.0 / value);
}
