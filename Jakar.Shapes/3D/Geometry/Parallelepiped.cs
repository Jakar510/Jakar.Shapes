// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes;


/// <summary> A parallelepiped: three pairs of parallel parallelogram faces. The 3D counterpart of a parallelogram. </summary>
[DefaultValue(nameof(Zero))]
[JsonModel]
public readonly partial struct Parallelepiped( ReadOnlyPoint3D a, ReadOnlyPoint3D b, ReadOnlyPoint3D c, ReadOnlyPoint3D d, ReadOnlyPoint3D e, ReadOnlyPoint3D f, ReadOnlyPoint3D g, ReadOnlyPoint3D h ) : IHexahedron<Parallelepiped>
{
    public static readonly Parallelepiped Invalid = new(ReadOnlyPoint3D.Invalid, ReadOnlyPoint3D.Invalid, ReadOnlyPoint3D.Invalid, ReadOnlyPoint3D.Invalid, ReadOnlyPoint3D.Invalid, ReadOnlyPoint3D.Invalid, ReadOnlyPoint3D.Invalid, ReadOnlyPoint3D.Invalid);
    public static readonly Parallelepiped Zero    = new(ReadOnlyPoint3D.Zero, ReadOnlyPoint3D.Zero, ReadOnlyPoint3D.Zero, ReadOnlyPoint3D.Zero, ReadOnlyPoint3D.Zero, ReadOnlyPoint3D.Zero, ReadOnlyPoint3D.Zero, ReadOnlyPoint3D.Zero);
    public static readonly Parallelepiped One     = new(ReadOnlyPoint3D.One, ReadOnlyPoint3D.One, ReadOnlyPoint3D.One, ReadOnlyPoint3D.One, ReadOnlyPoint3D.One, ReadOnlyPoint3D.One, ReadOnlyPoint3D.One, ReadOnlyPoint3D.One);

    public readonly ReadOnlyPoint3D A = a;
    public readonly ReadOnlyPoint3D B = b;
    public readonly ReadOnlyPoint3D C = c;
    public readonly ReadOnlyPoint3D D = d;
    public readonly ReadOnlyPoint3D E = e;
    public readonly ReadOnlyPoint3D F = f;
    public readonly ReadOnlyPoint3D G = g;
    public readonly ReadOnlyPoint3D H = h;


    static ref readonly Parallelepiped IShape3D<Parallelepiped>.Zero    => ref Zero;
    static ref readonly Parallelepiped IShape3D<Parallelepiped>.One     => ref One;
    static ref readonly Parallelepiped IShape3D<Parallelepiped>.Invalid => ref Invalid;
    bool IValidator.IsValid => this.IsValid();
    ReadOnlyPoint3D IShapeLocation3D.Location => this.Centroid();
    double IShapeLocation3D.X => this.Centroid().X;
    double IShapeLocation3D.Y => this.Centroid().Y;
    double IShapeLocation3D.Z => this.Centroid().Z;
    ReadOnlyPoint3D IHexahedron<Parallelepiped>.A => A;
    ReadOnlyPoint3D IHexahedron<Parallelepiped>.B => B;
    ReadOnlyPoint3D IHexahedron<Parallelepiped>.C => C;
    ReadOnlyPoint3D IHexahedron<Parallelepiped>.D => D;
    ReadOnlyPoint3D IHexahedron<Parallelepiped>.E => E;
    ReadOnlyPoint3D IHexahedron<Parallelepiped>.F => F;
    ReadOnlyPoint3D IHexahedron<Parallelepiped>.G => G;
    ReadOnlyPoint3D IHexahedron<Parallelepiped>.H => H;

    /// <summary> The solid spanned by three edge vectors from <paramref name="origin"/>: A is the origin, B = A + u, D = A + v and E = A + w. </summary>
    [Pure] public static Parallelepiped FromVectors( in ReadOnlyPoint3D origin, in ReadOnlyPoint3D u, in ReadOnlyPoint3D v, in ReadOnlyPoint3D w )
    {
        ReadOnlyPoint3D b = origin + u;
        ReadOnlyPoint3D d = origin + v;
        ReadOnlyPoint3D c = b      + v;
        return new Parallelepiped(origin, b, c, d, origin + w, b + w, c + w, d + w);
    }

    [Pure] public Cube ToCube() => new(A, B, C, D, E, F, G, H);


    [Pure] public static Parallelepiped Create( ReadOnlyPoint3D a, ReadOnlyPoint3D b, ReadOnlyPoint3D c, ReadOnlyPoint3D d, ReadOnlyPoint3D e, ReadOnlyPoint3D f, ReadOnlyPoint3D g, ReadOnlyPoint3D h ) => new(a, b, c, d, e, f, g, h);


    public int CompareTo( Parallelepiped other )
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

        return other is Parallelepiped x
                   ? CompareTo(x)
                   : throw new ExpectedValueTypeException(other, typeof(Parallelepiped));
    }
    public bool   Equals( Parallelepiped other ) => A.Equals(other.A) && B.Equals(other.B) && C.Equals(other.C) && D.Equals(other.D) && E.Equals(other.E) && F.Equals(other.F) && G.Equals(other.G) && H.Equals(other.H);
    public override bool   Equals( object? other ) => other is Parallelepiped x && Equals(x);
    public override int    GetHashCode()           => HashCode.Combine(A, B, C, D, E, F, G, H);
    public override string ToString()              => ToString(null, null);
    public string ToString( string? format, IFormatProvider? formatProvider ) => Shapes3D.Describe(this, format, $"{nameof(Parallelepiped)}<{nameof(A)}: {A}, {nameof(B)}: {B}, {nameof(C)}: {C}, {nameof(D)}: {D}, {nameof(E)}: {E}, {nameof(F)}: {F}, {nameof(G)}: {G}, {nameof(H)}: {H}>");


    public static bool operator ==( Parallelepiped? left, Parallelepiped? right ) => Nullable.Equals(left, right);
    public static bool operator ==( Parallelepiped  left, Parallelepiped  right ) => EqualityComparer<Parallelepiped>.Default.Equals(left, right);
    public static bool operator !=( Parallelepiped? left, Parallelepiped? right ) => !Nullable.Equals(left, right);
    public static bool operator !=( Parallelepiped  left, Parallelepiped  right ) => !EqualityComparer<Parallelepiped>.Default.Equals(left, right);
    public static bool operator >( Parallelepiped  left, Parallelepiped  right ) => Comparer<Parallelepiped>.Default.Compare(left, right) > 0;
    public static bool operator >=( Parallelepiped  left, Parallelepiped  right ) => Comparer<Parallelepiped>.Default.Compare(left, right) >= 0;
    public static bool operator <( Parallelepiped  left, Parallelepiped  right ) => Comparer<Parallelepiped>.Default.Compare(left, right) < 0;
    public static bool operator <=( Parallelepiped  left, Parallelepiped  right ) => Comparer<Parallelepiped>.Default.Compare(left, right) <= 0;

    public static Parallelepiped operator +( Parallelepiped self, Parallelepiped                                   value ) => Create(self.A + value.A, self.B + value.B, self.C + value.C, self.D + value.D, self.E + value.E, self.F + value.F, self.G + value.G, self.H + value.H);
    public static Parallelepiped operator -( Parallelepiped self, Parallelepiped                                   value ) => Create(self.A - value.A, self.B - value.B, self.C - value.C, self.D - value.D, self.E - value.E, self.F - value.F, self.G - value.G, self.H - value.H);
    public static Parallelepiped operator *( Parallelepiped self, Parallelepiped                                   value ) => Create(self.A * value.A, self.B * value.B, self.C * value.C, self.D * value.D, self.E * value.E, self.F * value.F, self.G * value.G, self.H * value.H);
    public static Parallelepiped operator /( Parallelepiped self, Parallelepiped                                   value ) => Create(self.A / value.A, self.B / value.B, self.C / value.C, self.D / value.D, self.E / value.E, self.F / value.F, self.G / value.G, self.H / value.H);
    public static Parallelepiped operator +( Parallelepiped self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.A + value, self.B + value, self.C + value, self.D + value, self.E + value, self.F + value, self.G + value, self.H + value);
    public static Parallelepiped operator -( Parallelepiped self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.A - value, self.B - value, self.C - value, self.D - value, self.E - value, self.F - value, self.G - value, self.H - value);
    public static Parallelepiped operator *( Parallelepiped self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.A * value, self.B * value, self.C * value, self.D * value, self.E * value, self.F * value, self.G * value, self.H * value);
    public static Parallelepiped operator /( Parallelepiped self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.A / value, self.B / value, self.C / value, self.D / value, self.E / value, self.F / value, self.G / value, self.H / value);
    public static Parallelepiped operator +( Parallelepiped self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.A + value, self.B + value, self.C + value, self.D + value, self.E + value, self.F + value, self.G + value, self.H + value);
    public static Parallelepiped operator -( Parallelepiped self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.A - value, self.B - value, self.C - value, self.D - value, self.E - value, self.F - value, self.G - value, self.H - value);
    public static Parallelepiped operator *( Parallelepiped self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.A * value, self.B * value, self.C * value, self.D * value, self.E * value, self.F * value, self.G * value, self.H * value);
    public static Parallelepiped operator /( Parallelepiped self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.A / value, self.B / value, self.C / value, self.D / value, self.E / value, self.F / value, self.G / value, self.H / value);
    public static Parallelepiped operator +( Parallelepiped self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.A + value, self.B + value, self.C + value, self.D + value, self.E + value, self.F + value, self.G + value, self.H + value);
    public static Parallelepiped operator -( Parallelepiped self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.A - value, self.B - value, self.C - value, self.D - value, self.E - value, self.F - value, self.G - value, self.H - value);
    public static Parallelepiped operator *( Parallelepiped self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.A * value, self.B * value, self.C * value, self.D * value, self.E * value, self.F * value, self.G * value, self.H * value);
    public static Parallelepiped operator /( Parallelepiped self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.A / value, self.B / value, self.C / value, self.D / value, self.E / value, self.F / value, self.G / value, self.H / value);
    public static Parallelepiped operator +( Parallelepiped self, int                                              value ) => Create(self.A + value, self.B + value, self.C + value, self.D + value, self.E + value, self.F + value, self.G + value, self.H + value);
    public static Parallelepiped operator -( Parallelepiped self, int                                              value ) => Create(self.A - value, self.B - value, self.C - value, self.D - value, self.E - value, self.F - value, self.G - value, self.H - value);
    public static Parallelepiped operator *( Parallelepiped self, int                                              value ) => Create(self.A * value, self.B * value, self.C * value, self.D * value, self.E * value, self.F * value, self.G * value, self.H * value);
    public static Parallelepiped operator /( Parallelepiped self, int                                              value ) => Create(self.A / value, self.B / value, self.C / value, self.D / value, self.E / value, self.F / value, self.G / value, self.H / value);
    public static Parallelepiped operator +( Parallelepiped self, float                                            value ) => Create(self.A + value, self.B + value, self.C + value, self.D + value, self.E + value, self.F + value, self.G + value, self.H + value);
    public static Parallelepiped operator -( Parallelepiped self, float                                            value ) => Create(self.A - value, self.B - value, self.C - value, self.D - value, self.E - value, self.F - value, self.G - value, self.H - value);
    public static Parallelepiped operator *( Parallelepiped self, float                                            value ) => Create(self.A * value, self.B * value, self.C * value, self.D * value, self.E * value, self.F * value, self.G * value, self.H * value);
    public static Parallelepiped operator /( Parallelepiped self, float                                            value ) => Create(self.A / value, self.B / value, self.C / value, self.D / value, self.E / value, self.F / value, self.G / value, self.H / value);
    public static Parallelepiped operator +( Parallelepiped self, double                                           value ) => Create(self.A + value, self.B + value, self.C + value, self.D + value, self.E + value, self.F + value, self.G + value, self.H + value);
    public static Parallelepiped operator -( Parallelepiped self, double                                           value ) => Create(self.A - value, self.B - value, self.C - value, self.D - value, self.E - value, self.F - value, self.G - value, self.H - value);
    public static Parallelepiped operator *( Parallelepiped self, double                                           value ) => Create(self.A * value, self.B * value, self.C * value, self.D * value, self.E * value, self.F * value, self.G * value, self.H * value);
    public static Parallelepiped operator /( Parallelepiped self, double                                           value ) => Create(self.A / value, self.B / value, self.C / value, self.D / value, self.E / value, self.F / value, self.G / value, self.H / value);
}
