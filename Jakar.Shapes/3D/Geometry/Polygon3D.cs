// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

using System.Collections;
using ZLinq;
using ZLinq.Linq;



namespace Jakar.Shapes;


/// <summary> A closed path through a sequence of 3D points: the last point joins back to the first. </summary>
[DefaultValue(nameof(Invalid))]
[JsonModel]
public readonly partial struct Polygon3D( params ReadOnlyPoint3D[]? points ) : ISpline3D<Polygon3D>
{
    // __empty must be declared before the sentinels that consume it; see Spline.
    private static readonly ReadOnlyPoint3D[] __empty = [];
    public static readonly  Polygon3D         Invalid = new(null);
    public static readonly  Polygon3D         Zero    = new(ReadOnlyPoint3D.Zero);
    public static readonly  Polygon3D         One     = new(ReadOnlyPoint3D.One);
    public readonly         ReadOnlyPoint3D[] Points  = points ?? __empty;


    public ref readonly ReadOnlyPoint3D this[ int   index ] => ref Points[index];
    public ref readonly ReadOnlyPoint3D this[ Index index ] => ref Points[index];
    public Spline3D this[ Range index ] { [Pure] get => new(Points[index]); }
    static ref readonly Polygon3D IShape3D<Polygon3D>.Zero    => ref Zero;
    static ref readonly Polygon3D IShape3D<Polygon3D>.One     => ref One;
    static ref readonly Polygon3D IShape3D<Polygon3D>.Invalid => ref Invalid;
    bool IValidator.IsValid => this.IsValid();
    [JsonMember(Ignore = true)] public ReadOnlySpan<ReadOnlyPoint3D> Span    => Points;
    [JsonMember(Ignore = true)] public int                          Length  => Points?.Length ?? 0;
    ReadOnlySpan<ReadOnlyPoint3D> ISpline3D<Polygon3D>.Points => Points;
    [JsonMember(Ignore = true)] public bool IsEmpty => Points is not { Length: > 1 };


    /// <summary> Copies <paramref name="points"/>, so callers can pass a stackalloc buffer. </summary>
    public Polygon3D( params ReadOnlySpan<ReadOnlyPoint3D> points ) : this(points.IsEmpty
                                                              ? __empty
                                                              : [.. points]) { }
    public Polygon3D() : this(null) { }


    public static implicit operator Polygon3D( ReadOnlyPoint3D[]? points ) => Create(points);


    [Pure] public static Polygon3D Create( params ReadOnlyPoint3D[]? points ) => new(points);

    /// <summary> Copies <paramref name="points"/>, so callers can pass a stackalloc buffer. </summary>
    [Pure] public static Polygon3D Create( params ReadOnlySpan<ReadOnlyPoint3D> points ) => new(points);


    [Pure] public Polygon3D Round() => new(AsValueEnumerable().Select(static x => x.Round()).ToArray());
    [Pure] public Polygon3D Floor() => new(AsValueEnumerable().Select(static x => x.Floor()).ToArray());


    [Pure] public ValueEnumerable<FromArray<ReadOnlyPoint3D>, ReadOnlyPoint3D> AsValueEnumerable() => new(new FromArray<ReadOnlyPoint3D>(Points));


    public int CompareTo( object? other, IComparer comparer ) => other is Polygon3D spline
                                                                     ? CompareTo(spline)
                                                                     : throw new ExpectedValueTypeException(other, typeof(Polygon3D));
    public int CompareTo( Polygon3D other, IComparer<Polygon3D> comparer ) => comparer.Compare(this, other);
    public int CompareTo( Polygon3D other )
    {
        int lengthComparison = Length.CompareTo(other.Length);
        if ( lengthComparison != 0 ) { return lengthComparison; }

        for ( int i = 0; i < Length; i++ )
        {
            int pointComparison = Points[i].CompareTo(other.Points[i]);
            if ( pointComparison != 0 ) { return pointComparison; }
        }

        return 0;
    }
    public int CompareTo( object? other )
    {
        if ( other is null ) { return 1; }

        return other is Polygon3D spline
                   ? CompareTo(spline)
                   : throw new ExpectedValueTypeException(other, typeof(Polygon3D));
    }
    public bool Equals( Polygon3D other ) => Span.SequenceEqual(other.Span);
    public override bool Equals( object? other ) => other is Polygon3D x && Equals(x);
    public override int GetHashCode()
    {
        HashCode hash = new();
        foreach ( ref readonly ReadOnlyPoint3D point in Span ) { hash.Add(point); }

        return hash.ToHashCode();
    }
    public override string ToString() => ToString(null, null);
    public string ToString( string? format, IFormatProvider? formatProvider ) => format switch
                                                                                {
                                                                                    "json" or "JSON" or "Json" => this.ToJson(),
                                                                                    "," or "-"                 => string.Join(format, AsValueEnumerable().Select(x => x.ToString(",", formatProvider)).ToArray()),
                                                                                    _                          => $"{nameof(Polygon3D)}<{nameof(Length)}: {Length}>"
                                                                                };


    public static bool operator ==( Polygon3D? left, Polygon3D? right ) => Nullable.Equals(left, right);
    public static bool operator ==( Polygon3D  left, Polygon3D  right ) => EqualityComparer<Polygon3D>.Default.Equals(left, right);
    public static bool operator !=( Polygon3D? left, Polygon3D? right ) => !Nullable.Equals(left, right);
    public static bool operator !=( Polygon3D  left, Polygon3D  right ) => !EqualityComparer<Polygon3D>.Default.Equals(left, right);
    public static bool operator >( Polygon3D  left, Polygon3D  right ) => Comparer<Polygon3D>.Default.Compare(left, right) > 0;
    public static bool operator >=( Polygon3D  left, Polygon3D  right ) => Comparer<Polygon3D>.Default.Compare(left, right) >= 0;
    public static bool operator <( Polygon3D  left, Polygon3D  right ) => Comparer<Polygon3D>.Default.Compare(left, right) < 0;
    public static bool operator <=( Polygon3D  left, Polygon3D  right ) => Comparer<Polygon3D>.Default.Compare(left, right) <= 0;

    public static Polygon3D operator +( Polygon3D self, int                                              value ) => self.Points.Create<ReadOnlyPoint3D>(( ref readonly ReadOnlyPoint3D x ) => x + value);
    public static Polygon3D operator -( Polygon3D self, int                                              value ) => self.Points.Create<ReadOnlyPoint3D>(( ref readonly ReadOnlyPoint3D x ) => x - value);
    public static Polygon3D operator *( Polygon3D self, int                                              value ) => self.Points.Create<ReadOnlyPoint3D>(( ref readonly ReadOnlyPoint3D x ) => x * value);
    public static Polygon3D operator /( Polygon3D self, int                                              value ) => self.Points.Create<ReadOnlyPoint3D>(( ref readonly ReadOnlyPoint3D x ) => x / value);
    public static Polygon3D operator +( Polygon3D self, float                                            value ) => self.Points.Create<ReadOnlyPoint3D>(( ref readonly ReadOnlyPoint3D x ) => x + value);
    public static Polygon3D operator -( Polygon3D self, float                                            value ) => self.Points.Create<ReadOnlyPoint3D>(( ref readonly ReadOnlyPoint3D x ) => x - value);
    public static Polygon3D operator *( Polygon3D self, float                                            value ) => self.Points.Create<ReadOnlyPoint3D>(( ref readonly ReadOnlyPoint3D x ) => x * value);
    public static Polygon3D operator /( Polygon3D self, float                                            value ) => self.Points.Create<ReadOnlyPoint3D>(( ref readonly ReadOnlyPoint3D x ) => x / value);
    public static Polygon3D operator +( Polygon3D self, double                                           value ) => self.Points.Create<ReadOnlyPoint3D>(( ref readonly ReadOnlyPoint3D x ) => x + value);
    public static Polygon3D operator -( Polygon3D self, double                                           value ) => self.Points.Create<ReadOnlyPoint3D>(( ref readonly ReadOnlyPoint3D x ) => x - value);
    public static Polygon3D operator *( Polygon3D self, double                                           value ) => self.Points.Create<ReadOnlyPoint3D>(( ref readonly ReadOnlyPoint3D x ) => x * value);
    public static Polygon3D operator /( Polygon3D self, double                                           value ) => self.Points.Create<ReadOnlyPoint3D>(( ref readonly ReadOnlyPoint3D x ) => x / value);
    public static Polygon3D operator +( Polygon3D self, (int xOffset, int yOffset, int zOffset)          value ) => self.Points.Create<ReadOnlyPoint3D>(( ref readonly ReadOnlyPoint3D x ) => x + value);
    public static Polygon3D operator -( Polygon3D self, (int xOffset, int yOffset, int zOffset)          value ) => self.Points.Create<ReadOnlyPoint3D>(( ref readonly ReadOnlyPoint3D x ) => x - value);
    public static Polygon3D operator *( Polygon3D self, (int xOffset, int yOffset, int zOffset)          value ) => self.Points.Create<ReadOnlyPoint3D>(( ref readonly ReadOnlyPoint3D x ) => x * value);
    public static Polygon3D operator /( Polygon3D self, (int xOffset, int yOffset, int zOffset)          value ) => self.Points.Create<ReadOnlyPoint3D>(( ref readonly ReadOnlyPoint3D x ) => x / value);
    public static Polygon3D operator +( Polygon3D self, (float xOffset, float yOffset, float zOffset)    value ) => self.Points.Create<ReadOnlyPoint3D>(( ref readonly ReadOnlyPoint3D x ) => x + value);
    public static Polygon3D operator -( Polygon3D self, (float xOffset, float yOffset, float zOffset)    value ) => self.Points.Create<ReadOnlyPoint3D>(( ref readonly ReadOnlyPoint3D x ) => x - value);
    public static Polygon3D operator *( Polygon3D self, (float xOffset, float yOffset, float zOffset)    value ) => self.Points.Create<ReadOnlyPoint3D>(( ref readonly ReadOnlyPoint3D x ) => x * value);
    public static Polygon3D operator /( Polygon3D self, (float xOffset, float yOffset, float zOffset)    value ) => self.Points.Create<ReadOnlyPoint3D>(( ref readonly ReadOnlyPoint3D x ) => x / value);
    public static Polygon3D operator +( Polygon3D self, (double xOffset, double yOffset, double zOffset) value ) => self.Points.Create<ReadOnlyPoint3D>(( ref readonly ReadOnlyPoint3D x ) => x + value);
    public static Polygon3D operator -( Polygon3D self, (double xOffset, double yOffset, double zOffset) value ) => self.Points.Create<ReadOnlyPoint3D>(( ref readonly ReadOnlyPoint3D x ) => x - value);
    public static Polygon3D operator *( Polygon3D self, (double xOffset, double yOffset, double zOffset) value ) => self.Points.Create<ReadOnlyPoint3D>(( ref readonly ReadOnlyPoint3D x ) => x * value);
    public static Polygon3D operator /( Polygon3D self, (double xOffset, double yOffset, double zOffset) value ) => self.Points.Create<ReadOnlyPoint3D>(( ref readonly ReadOnlyPoint3D x ) => x / value);
}
