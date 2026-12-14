// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes;


/// <summary> A rhombohedron: six congruent rhombus faces. The 3D counterpart of a rhombus. </summary>
[DefaultValue(nameof(Zero))]
[JsonModel]
public readonly partial struct Rhombohedron( ReadOnlyPoint3D a, ReadOnlyPoint3D b, ReadOnlyPoint3D c, ReadOnlyPoint3D d, ReadOnlyPoint3D e, ReadOnlyPoint3D f, ReadOnlyPoint3D g, ReadOnlyPoint3D h ) : IHexahedron<Rhombohedron>
{
    public static readonly Rhombohedron Invalid = new(ReadOnlyPoint3D.Invalid, ReadOnlyPoint3D.Invalid, ReadOnlyPoint3D.Invalid, ReadOnlyPoint3D.Invalid, ReadOnlyPoint3D.Invalid, ReadOnlyPoint3D.Invalid, ReadOnlyPoint3D.Invalid, ReadOnlyPoint3D.Invalid);
    public static readonly Rhombohedron Zero    = new(ReadOnlyPoint3D.Zero, ReadOnlyPoint3D.Zero, ReadOnlyPoint3D.Zero, ReadOnlyPoint3D.Zero, ReadOnlyPoint3D.Zero, ReadOnlyPoint3D.Zero, ReadOnlyPoint3D.Zero, ReadOnlyPoint3D.Zero);
    public static readonly Rhombohedron One     = new(ReadOnlyPoint3D.One, ReadOnlyPoint3D.One, ReadOnlyPoint3D.One, ReadOnlyPoint3D.One, ReadOnlyPoint3D.One, ReadOnlyPoint3D.One, ReadOnlyPoint3D.One, ReadOnlyPoint3D.One);

    public readonly ReadOnlyPoint3D A = a;
    public readonly ReadOnlyPoint3D B = b;
    public readonly ReadOnlyPoint3D C = c;
    public readonly ReadOnlyPoint3D D = d;
    public readonly ReadOnlyPoint3D E = e;
    public readonly ReadOnlyPoint3D F = f;
    public readonly ReadOnlyPoint3D G = g;
    public readonly ReadOnlyPoint3D H = h;


    static ref readonly Rhombohedron IShape3D<Rhombohedron>.Zero    => ref Zero;
    static ref readonly Rhombohedron IShape3D<Rhombohedron>.One     => ref One;
    static ref readonly Rhombohedron IShape3D<Rhombohedron>.Invalid => ref Invalid;
    bool IValidator.IsValid => this.IsValid();
    ReadOnlyPoint3D IShapeLocation3D.Location => this.Centroid();
    double IShapeLocation3D.X => this.Centroid().X;
    double IShapeLocation3D.Y => this.Centroid().Y;
    double IShapeLocation3D.Z => this.Centroid().Z;
    ReadOnlyPoint3D IHexahedron<Rhombohedron>.A => A;
    ReadOnlyPoint3D IHexahedron<Rhombohedron>.B => B;
    ReadOnlyPoint3D IHexahedron<Rhombohedron>.C => C;
    ReadOnlyPoint3D IHexahedron<Rhombohedron>.D => D;
    ReadOnlyPoint3D IHexahedron<Rhombohedron>.E => E;
    ReadOnlyPoint3D IHexahedron<Rhombohedron>.F => F;
    ReadOnlyPoint3D IHexahedron<Rhombohedron>.G => G;
    ReadOnlyPoint3D IHexahedron<Rhombohedron>.H => H;

    /// <summary> The solid spanned by three edge vectors from <paramref name="origin"/>: A is the origin, B = A + u, D = A + v and E = A + w. </summary>
    [Pure] public static Rhombohedron FromVectors( in ReadOnlyPoint3D origin, in ReadOnlyPoint3D u, in ReadOnlyPoint3D v, in ReadOnlyPoint3D w )
    {
        ReadOnlyPoint3D b = origin + u;
        ReadOnlyPoint3D d = origin + v;
        ReadOnlyPoint3D c = b      + v;
        return new Rhombohedron(origin, b, c, d, origin + w, b + w, c + w, d + w);
    }


    [Pure] public static Rhombohedron Create( ReadOnlyPoint3D a, ReadOnlyPoint3D b, ReadOnlyPoint3D c, ReadOnlyPoint3D d, ReadOnlyPoint3D e, ReadOnlyPoint3D f, ReadOnlyPoint3D g, ReadOnlyPoint3D h ) => new(a, b, c, d, e, f, g, h);


    public int CompareTo( Rhombohedron other )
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

        return other is Rhombohedron x
                   ? CompareTo(x)
                   : throw new ExpectedValueTypeException(other, typeof(Rhombohedron));
    }
    public bool   Equals( Rhombohedron other ) => A.Equals(other.A) && B.Equals(other.B) && C.Equals(other.C) && D.Equals(other.D) && E.Equals(other.E) && F.Equals(other.F) && G.Equals(other.G) && H.Equals(other.H);
    public override bool   Equals( object? other ) => other is Rhombohedron x && Equals(x);
    public override int    GetHashCode()           => HashCode.Combine(A, B, C, D, E, F, G, H);
    public override string ToString()              => ToString(null, null);
    public string ToString( string? format, IFormatProvider? formatProvider ) => Shapes3D.Describe(this, format, $"{nameof(Rhombohedron)}<{nameof(A)}: {A}, {nameof(B)}: {B}, {nameof(C)}: {C}, {nameof(D)}: {D}, {nameof(E)}: {E}, {nameof(F)}: {F}, {nameof(G)}: {G}, {nameof(H)}: {H}>");


    public static bool operator ==( Rhombohedron? left, Rhombohedron? right ) => Nullable.Equals(left, right);
    public static bool operator ==( Rhombohedron  left, Rhombohedron  right ) => EqualityComparer<Rhombohedron>.Default.Equals(left, right);
    public static bool operator !=( Rhombohedron? left, Rhombohedron? right ) => !Nullable.Equals(left, right);
    public static bool operator !=( Rhombohedron  left, Rhombohedron  right ) => !EqualityComparer<Rhombohedron>.Default.Equals(left, right);
    public static bool operator >( Rhombohedron  left, Rhombohedron  right ) => Comparer<Rhombohedron>.Default.Compare(left, right) > 0;
    public static bool operator >=( Rhombohedron  left, Rhombohedron  right ) => Comparer<Rhombohedron>.Default.Compare(left, right) >= 0;
    public static bool operator <( Rhombohedron  left, Rhombohedron  right ) => Comparer<Rhombohedron>.Default.Compare(left, right) < 0;
    public static bool operator <=( Rhombohedron  left, Rhombohedron  right ) => Comparer<Rhombohedron>.Default.Compare(left, right) <= 0;

    public static Rhombohedron operator +( Rhombohedron self, Rhombohedron                                     value ) => Create(self.A + value.A, self.B + value.B, self.C + value.C, self.D + value.D, self.E + value.E, self.F + value.F, self.G + value.G, self.H + value.H);
    public static Rhombohedron operator -( Rhombohedron self, Rhombohedron                                     value ) => Create(self.A - value.A, self.B - value.B, self.C - value.C, self.D - value.D, self.E - value.E, self.F - value.F, self.G - value.G, self.H - value.H);
    public static Rhombohedron operator *( Rhombohedron self, Rhombohedron                                     value ) => Create(self.A * value.A, self.B * value.B, self.C * value.C, self.D * value.D, self.E * value.E, self.F * value.F, self.G * value.G, self.H * value.H);
    public static Rhombohedron operator /( Rhombohedron self, Rhombohedron                                     value ) => Create(self.A / value.A, self.B / value.B, self.C / value.C, self.D / value.D, self.E / value.E, self.F / value.F, self.G / value.G, self.H / value.H);
    public static Rhombohedron operator +( Rhombohedron self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.A + value, self.B + value, self.C + value, self.D + value, self.E + value, self.F + value, self.G + value, self.H + value);
    public static Rhombohedron operator -( Rhombohedron self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.A - value, self.B - value, self.C - value, self.D - value, self.E - value, self.F - value, self.G - value, self.H - value);
    public static Rhombohedron operator *( Rhombohedron self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.A * value, self.B * value, self.C * value, self.D * value, self.E * value, self.F * value, self.G * value, self.H * value);
    public static Rhombohedron operator /( Rhombohedron self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.A / value, self.B / value, self.C / value, self.D / value, self.E / value, self.F / value, self.G / value, self.H / value);
    public static Rhombohedron operator +( Rhombohedron self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.A + value, self.B + value, self.C + value, self.D + value, self.E + value, self.F + value, self.G + value, self.H + value);
    public static Rhombohedron operator -( Rhombohedron self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.A - value, self.B - value, self.C - value, self.D - value, self.E - value, self.F - value, self.G - value, self.H - value);
    public static Rhombohedron operator *( Rhombohedron self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.A * value, self.B * value, self.C * value, self.D * value, self.E * value, self.F * value, self.G * value, self.H * value);
    public static Rhombohedron operator /( Rhombohedron self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.A / value, self.B / value, self.C / value, self.D / value, self.E / value, self.F / value, self.G / value, self.H / value);
    public static Rhombohedron operator +( Rhombohedron self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.A + value, self.B + value, self.C + value, self.D + value, self.E + value, self.F + value, self.G + value, self.H + value);
    public static Rhombohedron operator -( Rhombohedron self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.A - value, self.B - value, self.C - value, self.D - value, self.E - value, self.F - value, self.G - value, self.H - value);
    public static Rhombohedron operator *( Rhombohedron self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.A * value, self.B * value, self.C * value, self.D * value, self.E * value, self.F * value, self.G * value, self.H * value);
    public static Rhombohedron operator /( Rhombohedron self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.A / value, self.B / value, self.C / value, self.D / value, self.E / value, self.F / value, self.G / value, self.H / value);
    public static Rhombohedron operator +( Rhombohedron self, int                                              value ) => Create(self.A + value, self.B + value, self.C + value, self.D + value, self.E + value, self.F + value, self.G + value, self.H + value);
    public static Rhombohedron operator -( Rhombohedron self, int                                              value ) => Create(self.A - value, self.B - value, self.C - value, self.D - value, self.E - value, self.F - value, self.G - value, self.H - value);
    public static Rhombohedron operator *( Rhombohedron self, int                                              value ) => Create(self.A * value, self.B * value, self.C * value, self.D * value, self.E * value, self.F * value, self.G * value, self.H * value);
    public static Rhombohedron operator /( Rhombohedron self, int                                              value ) => Create(self.A / value, self.B / value, self.C / value, self.D / value, self.E / value, self.F / value, self.G / value, self.H / value);
    public static Rhombohedron operator +( Rhombohedron self, float                                            value ) => Create(self.A + value, self.B + value, self.C + value, self.D + value, self.E + value, self.F + value, self.G + value, self.H + value);
    public static Rhombohedron operator -( Rhombohedron self, float                                            value ) => Create(self.A - value, self.B - value, self.C - value, self.D - value, self.E - value, self.F - value, self.G - value, self.H - value);
    public static Rhombohedron operator *( Rhombohedron self, float                                            value ) => Create(self.A * value, self.B * value, self.C * value, self.D * value, self.E * value, self.F * value, self.G * value, self.H * value);
    public static Rhombohedron operator /( Rhombohedron self, float                                            value ) => Create(self.A / value, self.B / value, self.C / value, self.D / value, self.E / value, self.F / value, self.G / value, self.H / value);
    public static Rhombohedron operator +( Rhombohedron self, double                                           value ) => Create(self.A + value, self.B + value, self.C + value, self.D + value, self.E + value, self.F + value, self.G + value, self.H + value);
    public static Rhombohedron operator -( Rhombohedron self, double                                           value ) => Create(self.A - value, self.B - value, self.C - value, self.D - value, self.E - value, self.F - value, self.G - value, self.H - value);
    public static Rhombohedron operator *( Rhombohedron self, double                                           value ) => Create(self.A * value, self.B * value, self.C * value, self.D * value, self.E * value, self.F * value, self.G * value, self.H * value);
    public static Rhombohedron operator /( Rhombohedron self, double                                           value ) => Create(self.A / value, self.B / value, self.C / value, self.D / value, self.E / value, self.F / value, self.G / value, self.H / value);
}
