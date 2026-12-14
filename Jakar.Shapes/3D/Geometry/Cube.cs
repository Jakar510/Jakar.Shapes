// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes;


/// <summary> A cube: six square faces. The 3D counterpart of a square. Use <c>IsCube()</c> when the shape has to be checked. </summary>
[DefaultValue(nameof(Zero))]
[JsonModel]
public readonly partial struct Cube( ReadOnlyPoint3D a, ReadOnlyPoint3D b, ReadOnlyPoint3D c, ReadOnlyPoint3D d, ReadOnlyPoint3D e, ReadOnlyPoint3D f, ReadOnlyPoint3D g, ReadOnlyPoint3D h ) : IHexahedron<Cube>
{
    public static readonly Cube Invalid = new(ReadOnlyPoint3D.Invalid, ReadOnlyPoint3D.Invalid, ReadOnlyPoint3D.Invalid, ReadOnlyPoint3D.Invalid, ReadOnlyPoint3D.Invalid, ReadOnlyPoint3D.Invalid, ReadOnlyPoint3D.Invalid, ReadOnlyPoint3D.Invalid);
    public static readonly Cube Zero    = new(ReadOnlyPoint3D.Zero, ReadOnlyPoint3D.Zero, ReadOnlyPoint3D.Zero, ReadOnlyPoint3D.Zero, ReadOnlyPoint3D.Zero, ReadOnlyPoint3D.Zero, ReadOnlyPoint3D.Zero, ReadOnlyPoint3D.Zero);
    public static readonly Cube One     = new(ReadOnlyPoint3D.One, ReadOnlyPoint3D.One, ReadOnlyPoint3D.One, ReadOnlyPoint3D.One, ReadOnlyPoint3D.One, ReadOnlyPoint3D.One, ReadOnlyPoint3D.One, ReadOnlyPoint3D.One);

    public readonly ReadOnlyPoint3D A = a;
    public readonly ReadOnlyPoint3D B = b;
    public readonly ReadOnlyPoint3D C = c;
    public readonly ReadOnlyPoint3D D = d;
    public readonly ReadOnlyPoint3D E = e;
    public readonly ReadOnlyPoint3D F = f;
    public readonly ReadOnlyPoint3D G = g;
    public readonly ReadOnlyPoint3D H = h;


    static ref readonly Cube IShape3D<Cube>.Zero    => ref Zero;
    static ref readonly Cube IShape3D<Cube>.One     => ref One;
    static ref readonly Cube IShape3D<Cube>.Invalid => ref Invalid;
    bool IValidator.IsValid => this.IsValid();
    ReadOnlyPoint3D IShapeLocation3D.Location => this.Centroid();
    double IShapeLocation3D.X => this.Centroid().X;
    double IShapeLocation3D.Y => this.Centroid().Y;
    double IShapeLocation3D.Z => this.Centroid().Z;
    ReadOnlyPoint3D IHexahedron<Cube>.A => A;
    ReadOnlyPoint3D IHexahedron<Cube>.B => B;
    ReadOnlyPoint3D IHexahedron<Cube>.C => C;
    ReadOnlyPoint3D IHexahedron<Cube>.D => D;
    ReadOnlyPoint3D IHexahedron<Cube>.E => E;
    ReadOnlyPoint3D IHexahedron<Cube>.F => F;
    ReadOnlyPoint3D IHexahedron<Cube>.G => G;
    ReadOnlyPoint3D IHexahedron<Cube>.H => H;

    /// <summary> The axis-aligned cube with its minimum corner at <paramref name="origin"/>. </summary>
    [Pure] public static Cube FromEdge( in ReadOnlyPoint3D origin, double edge ) => Parallelepiped.FromVectors(origin, new ReadOnlyPoint3D(edge, 0, 0), new ReadOnlyPoint3D(0, edge, 0), new ReadOnlyPoint3D(0, 0, edge)).ToCube();


    [Pure] public static Cube Create( ReadOnlyPoint3D a, ReadOnlyPoint3D b, ReadOnlyPoint3D c, ReadOnlyPoint3D d, ReadOnlyPoint3D e, ReadOnlyPoint3D f, ReadOnlyPoint3D g, ReadOnlyPoint3D h ) => new(a, b, c, d, e, f, g, h);


    public int CompareTo( Cube other )
    {
        int c0 = A.CompareTo(other.A);
        if ( c0 != 0 ) { return c0; }

        int c1 = B.CompareTo(other.B);
        if ( c1 != 0 ) { return c1; }

        int c2 = C.CompareTo(other.C);
        if ( c2 != 0 ) { return c2; }

        int c3 = D.CompareTo(other.D);
        if ( c3 != 0 ) { return c3; }

        int c4 = E.CompareTo(other.E);
        if ( c4 != 0 ) { return c4; }

        int c5 = F.CompareTo(other.F);
        if ( c5 != 0 ) { return c5; }

        int c6 = G.CompareTo(other.G);
        if ( c6 != 0 ) { return c6; }

        return H.CompareTo(other.H);
    }
    public int CompareTo( object? other )
    {
        if ( other is null ) { return 1; }

        return other is Cube x
                   ? CompareTo(x)
                   : throw new ExpectedValueTypeException(other, typeof(Cube));
    }
    public bool   Equals( Cube other ) => A.Equals(other.A) && B.Equals(other.B) && C.Equals(other.C) && D.Equals(other.D) && E.Equals(other.E) && F.Equals(other.F) && G.Equals(other.G) && H.Equals(other.H);
    public override bool   Equals( object? other ) => other is Cube x && Equals(x);
    public override int    GetHashCode()           => HashCode.Combine(A, B, C, D, E, F, G, H);
    public override string ToString()              => ToString(null, null);
    public string ToString( string? format, IFormatProvider? formatProvider ) => Shapes3D.Describe(this, format, $"{nameof(Cube)}<{nameof(A)}: {A}, {nameof(B)}: {B}, {nameof(C)}: {C}, {nameof(D)}: {D}, {nameof(E)}: {E}, {nameof(F)}: {F}, {nameof(G)}: {G}, {nameof(H)}: {H}>");


    public static bool operator ==( Cube? left, Cube? right ) => Nullable.Equals(left, right);
    public static bool operator ==( Cube  left, Cube  right ) => EqualityComparer<Cube>.Default.Equals(left, right);
    public static bool operator !=( Cube? left, Cube? right ) => !Nullable.Equals(left, right);
    public static bool operator !=( Cube  left, Cube  right ) => !EqualityComparer<Cube>.Default.Equals(left, right);
    public static bool operator >( Cube  left, Cube  right ) => Comparer<Cube>.Default.Compare(left, right) > 0;
    public static bool operator >=( Cube  left, Cube  right ) => Comparer<Cube>.Default.Compare(left, right) >= 0;
    public static bool operator <( Cube  left, Cube  right ) => Comparer<Cube>.Default.Compare(left, right) < 0;
    public static bool operator <=( Cube  left, Cube  right ) => Comparer<Cube>.Default.Compare(left, right) <= 0;

    public static Cube operator +( Cube self, Cube                                             value ) => Create(self.A + value.A, self.B + value.B, self.C + value.C, self.D + value.D, self.E + value.E, self.F + value.F, self.G + value.G, self.H + value.H);
    public static Cube operator -( Cube self, Cube                                             value ) => Create(self.A - value.A, self.B - value.B, self.C - value.C, self.D - value.D, self.E - value.E, self.F - value.F, self.G - value.G, self.H - value.H);
    public static Cube operator *( Cube self, Cube                                             value ) => Create(self.A * value.A, self.B * value.B, self.C * value.C, self.D * value.D, self.E * value.E, self.F * value.F, self.G * value.G, self.H * value.H);
    public static Cube operator /( Cube self, Cube                                             value ) => Create(self.A / value.A, self.B / value.B, self.C / value.C, self.D / value.D, self.E / value.E, self.F / value.F, self.G / value.G, self.H / value.H);
    public static Cube operator +( Cube self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.A + value, self.B + value, self.C + value, self.D + value, self.E + value, self.F + value, self.G + value, self.H + value);
    public static Cube operator -( Cube self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.A - value, self.B - value, self.C - value, self.D - value, self.E - value, self.F - value, self.G - value, self.H - value);
    public static Cube operator *( Cube self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.A * value, self.B * value, self.C * value, self.D * value, self.E * value, self.F * value, self.G * value, self.H * value);
    public static Cube operator /( Cube self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.A / value, self.B / value, self.C / value, self.D / value, self.E / value, self.F / value, self.G / value, self.H / value);
    public static Cube operator +( Cube self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.A + value, self.B + value, self.C + value, self.D + value, self.E + value, self.F + value, self.G + value, self.H + value);
    public static Cube operator -( Cube self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.A - value, self.B - value, self.C - value, self.D - value, self.E - value, self.F - value, self.G - value, self.H - value);
    public static Cube operator *( Cube self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.A * value, self.B * value, self.C * value, self.D * value, self.E * value, self.F * value, self.G * value, self.H * value);
    public static Cube operator /( Cube self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.A / value, self.B / value, self.C / value, self.D / value, self.E / value, self.F / value, self.G / value, self.H / value);
    public static Cube operator +( Cube self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.A + value, self.B + value, self.C + value, self.D + value, self.E + value, self.F + value, self.G + value, self.H + value);
    public static Cube operator -( Cube self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.A - value, self.B - value, self.C - value, self.D - value, self.E - value, self.F - value, self.G - value, self.H - value);
    public static Cube operator *( Cube self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.A * value, self.B * value, self.C * value, self.D * value, self.E * value, self.F * value, self.G * value, self.H * value);
    public static Cube operator /( Cube self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.A / value, self.B / value, self.C / value, self.D / value, self.E / value, self.F / value, self.G / value, self.H / value);
    public static Cube operator +( Cube self, int                                              value ) => Create(self.A + value, self.B + value, self.C + value, self.D + value, self.E + value, self.F + value, self.G + value, self.H + value);
    public static Cube operator -( Cube self, int                                              value ) => Create(self.A - value, self.B - value, self.C - value, self.D - value, self.E - value, self.F - value, self.G - value, self.H - value);
    public static Cube operator *( Cube self, int                                              value ) => Create(self.A * value, self.B * value, self.C * value, self.D * value, self.E * value, self.F * value, self.G * value, self.H * value);
    public static Cube operator /( Cube self, int                                              value ) => Create(self.A / value, self.B / value, self.C / value, self.D / value, self.E / value, self.F / value, self.G / value, self.H / value);
    public static Cube operator +( Cube self, float                                            value ) => Create(self.A + value, self.B + value, self.C + value, self.D + value, self.E + value, self.F + value, self.G + value, self.H + value);
    public static Cube operator -( Cube self, float                                            value ) => Create(self.A - value, self.B - value, self.C - value, self.D - value, self.E - value, self.F - value, self.G - value, self.H - value);
    public static Cube operator *( Cube self, float                                            value ) => Create(self.A * value, self.B * value, self.C * value, self.D * value, self.E * value, self.F * value, self.G * value, self.H * value);
    public static Cube operator /( Cube self, float                                            value ) => Create(self.A / value, self.B / value, self.C / value, self.D / value, self.E / value, self.F / value, self.G / value, self.H / value);
    public static Cube operator +( Cube self, double                                           value ) => Create(self.A + value, self.B + value, self.C + value, self.D + value, self.E + value, self.F + value, self.G + value, self.H + value);
    public static Cube operator -( Cube self, double                                           value ) => Create(self.A - value, self.B - value, self.C - value, self.D - value, self.E - value, self.F - value, self.G - value, self.H - value);
    public static Cube operator *( Cube self, double                                           value ) => Create(self.A * value, self.B * value, self.C * value, self.D * value, self.E * value, self.F * value, self.G * value, self.H * value);
    public static Cube operator /( Cube self, double                                           value ) => Create(self.A / value, self.B / value, self.C / value, self.D / value, self.E / value, self.F / value, self.G / value, self.H / value);
}
