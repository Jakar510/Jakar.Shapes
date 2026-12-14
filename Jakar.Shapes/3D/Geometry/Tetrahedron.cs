// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes;


/// <summary> A solid with four triangular faces, the 3D counterpart of a triangle. </summary>
[DefaultValue(nameof(Zero))]
[JsonModel]
public readonly partial struct Tetrahedron( ReadOnlyPoint3D a, ReadOnlyPoint3D b, ReadOnlyPoint3D c, ReadOnlyPoint3D d ) : ITetrahedron<Tetrahedron>
{
    public static readonly Tetrahedron Invalid = new(ReadOnlyPoint3D.Invalid, ReadOnlyPoint3D.Invalid, ReadOnlyPoint3D.Invalid, ReadOnlyPoint3D.Invalid);
    public static readonly Tetrahedron Zero    = new(ReadOnlyPoint3D.Zero, ReadOnlyPoint3D.Zero, ReadOnlyPoint3D.Zero, ReadOnlyPoint3D.Zero);
    public static readonly Tetrahedron One     = new(ReadOnlyPoint3D.One, ReadOnlyPoint3D.One, ReadOnlyPoint3D.One, ReadOnlyPoint3D.One);

    public readonly ReadOnlyPoint3D A = a;
    public readonly ReadOnlyPoint3D B = b;
    public readonly ReadOnlyPoint3D C = c;
    public readonly ReadOnlyPoint3D D = d;


    static ref readonly Tetrahedron IShape3D<Tetrahedron>.Zero    => ref Zero;
    static ref readonly Tetrahedron IShape3D<Tetrahedron>.One     => ref One;
    static ref readonly Tetrahedron IShape3D<Tetrahedron>.Invalid => ref Invalid;
    bool IValidator.IsValid => this.IsValid();
    ReadOnlyPoint3D IShapeLocation3D.Location => this.Centroid();
    double IShapeLocation3D.X => this.Centroid().X;
    double IShapeLocation3D.Y => this.Centroid().Y;
    double IShapeLocation3D.Z => this.Centroid().Z;
    ReadOnlyPoint3D ITetrahedron<Tetrahedron>.A => A;
    ReadOnlyPoint3D ITetrahedron<Tetrahedron>.B => B;
    ReadOnlyPoint3D ITetrahedron<Tetrahedron>.C => C;
    ReadOnlyPoint3D ITetrahedron<Tetrahedron>.D => D;



    [Pure] public static Tetrahedron Create( ReadOnlyPoint3D a, ReadOnlyPoint3D b, ReadOnlyPoint3D c, ReadOnlyPoint3D d ) => new(a, b, c, d);


    public int CompareTo( Tetrahedron other )
    {
        int c0 = A.CompareTo(other.A);
        if ( c0 != 0 ) { return c0; }

        int c1 = B.CompareTo(other.B);
        if ( c1 != 0 ) { return c1; }

        int c2 = C.CompareTo(other.C);
        if ( c2 != 0 ) { return c2; }

        return D.CompareTo(other.D);
    }
    public int CompareTo( object? other )
    {
        if ( other is null ) { return 1; }

        return other is Tetrahedron x
                   ? CompareTo(x)
                   : throw new ExpectedValueTypeException(other, typeof(Tetrahedron));
    }
    public bool   Equals( Tetrahedron other ) => A.Equals(other.A) && B.Equals(other.B) && C.Equals(other.C) && D.Equals(other.D);
    public override bool   Equals( object? other ) => other is Tetrahedron x && Equals(x);
    public override int    GetHashCode()           => HashCode.Combine(A, B, C, D);
    public override string ToString()              => ToString(null, null);
    public string ToString( string? format, IFormatProvider? formatProvider ) => Shapes3D.Describe(this, format, $"{nameof(Tetrahedron)}<{nameof(A)}: {A}, {nameof(B)}: {B}, {nameof(C)}: {C}, {nameof(D)}: {D}>");


    public static bool operator ==( Tetrahedron? left, Tetrahedron? right ) => Nullable.Equals(left, right);
    public static bool operator ==( Tetrahedron  left, Tetrahedron  right ) => EqualityComparer<Tetrahedron>.Default.Equals(left, right);
    public static bool operator !=( Tetrahedron? left, Tetrahedron? right ) => !Nullable.Equals(left, right);
    public static bool operator !=( Tetrahedron  left, Tetrahedron  right ) => !EqualityComparer<Tetrahedron>.Default.Equals(left, right);
    public static bool operator >( Tetrahedron  left, Tetrahedron  right ) => Comparer<Tetrahedron>.Default.Compare(left, right) > 0;
    public static bool operator >=( Tetrahedron  left, Tetrahedron  right ) => Comparer<Tetrahedron>.Default.Compare(left, right) >= 0;
    public static bool operator <( Tetrahedron  left, Tetrahedron  right ) => Comparer<Tetrahedron>.Default.Compare(left, right) < 0;
    public static bool operator <=( Tetrahedron  left, Tetrahedron  right ) => Comparer<Tetrahedron>.Default.Compare(left, right) <= 0;

    public static Tetrahedron operator +( Tetrahedron self, Tetrahedron                                      value ) => Create(self.A + value.A, self.B + value.B, self.C + value.C, self.D + value.D);
    public static Tetrahedron operator -( Tetrahedron self, Tetrahedron                                      value ) => Create(self.A - value.A, self.B - value.B, self.C - value.C, self.D - value.D);
    public static Tetrahedron operator *( Tetrahedron self, Tetrahedron                                      value ) => Create(self.A * value.A, self.B * value.B, self.C * value.C, self.D * value.D);
    public static Tetrahedron operator /( Tetrahedron self, Tetrahedron                                      value ) => Create(self.A / value.A, self.B / value.B, self.C / value.C, self.D / value.D);
    public static Tetrahedron operator +( Tetrahedron self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.A + value, self.B + value, self.C + value, self.D + value);
    public static Tetrahedron operator -( Tetrahedron self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.A - value, self.B - value, self.C - value, self.D - value);
    public static Tetrahedron operator *( Tetrahedron self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.A * value, self.B * value, self.C * value, self.D * value);
    public static Tetrahedron operator /( Tetrahedron self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.A / value, self.B / value, self.C / value, self.D / value);
    public static Tetrahedron operator +( Tetrahedron self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.A + value, self.B + value, self.C + value, self.D + value);
    public static Tetrahedron operator -( Tetrahedron self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.A - value, self.B - value, self.C - value, self.D - value);
    public static Tetrahedron operator *( Tetrahedron self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.A * value, self.B * value, self.C * value, self.D * value);
    public static Tetrahedron operator /( Tetrahedron self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.A / value, self.B / value, self.C / value, self.D / value);
    public static Tetrahedron operator +( Tetrahedron self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.A + value, self.B + value, self.C + value, self.D + value);
    public static Tetrahedron operator -( Tetrahedron self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.A - value, self.B - value, self.C - value, self.D - value);
    public static Tetrahedron operator *( Tetrahedron self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.A * value, self.B * value, self.C * value, self.D * value);
    public static Tetrahedron operator /( Tetrahedron self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.A / value, self.B / value, self.C / value, self.D / value);
    public static Tetrahedron operator +( Tetrahedron self, int                                              value ) => Create(self.A + value, self.B + value, self.C + value, self.D + value);
    public static Tetrahedron operator -( Tetrahedron self, int                                              value ) => Create(self.A - value, self.B - value, self.C - value, self.D - value);
    public static Tetrahedron operator *( Tetrahedron self, int                                              value ) => Create(self.A * value, self.B * value, self.C * value, self.D * value);
    public static Tetrahedron operator /( Tetrahedron self, int                                              value ) => Create(self.A / value, self.B / value, self.C / value, self.D / value);
    public static Tetrahedron operator +( Tetrahedron self, float                                            value ) => Create(self.A + value, self.B + value, self.C + value, self.D + value);
    public static Tetrahedron operator -( Tetrahedron self, float                                            value ) => Create(self.A - value, self.B - value, self.C - value, self.D - value);
    public static Tetrahedron operator *( Tetrahedron self, float                                            value ) => Create(self.A * value, self.B * value, self.C * value, self.D * value);
    public static Tetrahedron operator /( Tetrahedron self, float                                            value ) => Create(self.A / value, self.B / value, self.C / value, self.D / value);
    public static Tetrahedron operator +( Tetrahedron self, double                                           value ) => Create(self.A + value, self.B + value, self.C + value, self.D + value);
    public static Tetrahedron operator -( Tetrahedron self, double                                           value ) => Create(self.A - value, self.B - value, self.C - value, self.D - value);
    public static Tetrahedron operator *( Tetrahedron self, double                                           value ) => Create(self.A * value, self.B * value, self.C * value, self.D * value);
    public static Tetrahedron operator /( Tetrahedron self, double                                           value ) => Create(self.A / value, self.B / value, self.C / value, self.D / value);
}
