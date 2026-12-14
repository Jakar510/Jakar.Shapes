// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes;


/// <summary> A line segment in space. When IsFinite is false it stands for the infinite line through Start and End. </summary>
[DefaultValue(nameof(Zero))]
[JsonModel]
public readonly partial struct ReadOnlyLine3D( ReadOnlyPoint3D start, ReadOnlyPoint3D end, bool isFinite = true ) : ILine3D<ReadOnlyLine3D>, IMathOperators<ReadOnlyLine3D>
{
    public static readonly ReadOnlyLine3D Invalid = new(ReadOnlyPoint3D.Invalid, ReadOnlyPoint3D.Invalid);
    public static readonly ReadOnlyLine3D Zero    = new(ReadOnlyPoint3D.Zero, ReadOnlyPoint3D.Zero);
    public static readonly ReadOnlyLine3D One     = new(ReadOnlyPoint3D.Zero, ReadOnlyPoint3D.One);

    public readonly ReadOnlyPoint3D Start    = start;
    public readonly ReadOnlyPoint3D End      = end;
    public readonly bool            IsFinite = isFinite;


    static ref readonly ReadOnlyLine3D IShape3D<ReadOnlyLine3D>.Zero    => ref Zero;
    static ref readonly ReadOnlyLine3D IShape3D<ReadOnlyLine3D>.One     => ref One;
    static ref readonly ReadOnlyLine3D IShape3D<ReadOnlyLine3D>.Invalid => ref Invalid;
    bool IValidator.IsValid => this.IsValid();
    ReadOnlyPoint3D ILine3D<ReadOnlyLine3D>.Start    => Start;
    ReadOnlyPoint3D ILine3D<ReadOnlyLine3D>.End      => End;
    bool ILine3D<ReadOnlyLine3D>.IsFinite => IsFinite;
    [JsonMember(Ignore = true)] public double Length => Start.DistanceTo(End);


    public static implicit operator ReadOnlyLine3D( int    other ) => new(ReadOnlyPoint3D.Zero, other);
    public static implicit operator ReadOnlyLine3D( long   other ) => new(ReadOnlyPoint3D.Zero, other);
    public static implicit operator ReadOnlyLine3D( float  other ) => new(ReadOnlyPoint3D.Zero, other);
    public static implicit operator ReadOnlyLine3D( double other ) => new(ReadOnlyPoint3D.Zero, other);


    [Pure] public static ReadOnlyLine3D Create( in ReadOnlyPoint3D start, in ReadOnlyPoint3D end, bool isFinite = true ) => new(start, end, isFinite);


    public int CompareTo( ReadOnlyLine3D other )
    {
        int c0 = Start.CompareTo(other.Start);
        if ( c0 != 0 ) { return c0; }

        int c1 = End.CompareTo(other.End);
        if ( c1 != 0 ) { return c1; }

        return IsFinite.CompareTo(other.IsFinite);
    }
    public int CompareTo( object? other )
    {
        if ( other is null ) { return 1; }

        return other is ReadOnlyLine3D x
                   ? CompareTo(x)
                   : throw new ExpectedValueTypeException(other, typeof(ReadOnlyLine3D));
    }
    public bool   Equals( ReadOnlyLine3D other ) => Start.Equals(other.Start) && End.Equals(other.End) && IsFinite.Equals(other.IsFinite);
    public override bool   Equals( object? other ) => other is ReadOnlyLine3D x && Equals(x);
    public override int    GetHashCode()           => HashCode.Combine(Start, End, IsFinite);
    public override string ToString()              => ToString(null, null);
    public string ToString( string? format, IFormatProvider? formatProvider ) => Shapes3D.Describe(this, format, $"{nameof(ReadOnlyLine3D)}<{nameof(Start)}: {Start}, {nameof(End)}: {End}, {nameof(IsFinite)}: {IsFinite}>");


    public static bool operator ==( ReadOnlyLine3D? left, ReadOnlyLine3D? right ) => Nullable.Equals(left, right);
    public static bool operator ==( ReadOnlyLine3D  left, ReadOnlyLine3D  right ) => EqualityComparer<ReadOnlyLine3D>.Default.Equals(left, right);
    public static bool operator !=( ReadOnlyLine3D? left, ReadOnlyLine3D? right ) => !Nullable.Equals(left, right);
    public static bool operator !=( ReadOnlyLine3D  left, ReadOnlyLine3D  right ) => !EqualityComparer<ReadOnlyLine3D>.Default.Equals(left, right);
    public static bool operator >( ReadOnlyLine3D  left, ReadOnlyLine3D  right ) => Comparer<ReadOnlyLine3D>.Default.Compare(left, right) > 0;
    public static bool operator >=( ReadOnlyLine3D  left, ReadOnlyLine3D  right ) => Comparer<ReadOnlyLine3D>.Default.Compare(left, right) >= 0;
    public static bool operator <( ReadOnlyLine3D  left, ReadOnlyLine3D  right ) => Comparer<ReadOnlyLine3D>.Default.Compare(left, right) < 0;
    public static bool operator <=( ReadOnlyLine3D  left, ReadOnlyLine3D  right ) => Comparer<ReadOnlyLine3D>.Default.Compare(left, right) <= 0;

    public static ReadOnlyLine3D operator +( ReadOnlyLine3D self, ReadOnlyLine3D                                   value ) => Create(self.Start + value.Start, self.End + value.End, self.IsFinite);
    public static ReadOnlyLine3D operator -( ReadOnlyLine3D self, ReadOnlyLine3D                                   value ) => Create(self.Start - value.Start, self.End - value.End, self.IsFinite);
    public static ReadOnlyLine3D operator *( ReadOnlyLine3D self, ReadOnlyLine3D                                   value ) => Create(self.Start * value.Start, self.End * value.End, self.IsFinite);
    public static ReadOnlyLine3D operator /( ReadOnlyLine3D self, ReadOnlyLine3D                                   value ) => Create(self.Start / value.Start, self.End / value.End, self.IsFinite);
    public static ReadOnlyLine3D operator +( ReadOnlyLine3D self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.Start + value, self.End + value, self.IsFinite);
    public static ReadOnlyLine3D operator -( ReadOnlyLine3D self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.Start - value, self.End - value, self.IsFinite);
    public static ReadOnlyLine3D operator *( ReadOnlyLine3D self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.Start * value, self.End * value, self.IsFinite);
    public static ReadOnlyLine3D operator /( ReadOnlyLine3D self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.Start / value, self.End / value, self.IsFinite);
    public static ReadOnlyLine3D operator +( ReadOnlyLine3D self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.Start + value, self.End + value, self.IsFinite);
    public static ReadOnlyLine3D operator -( ReadOnlyLine3D self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.Start - value, self.End - value, self.IsFinite);
    public static ReadOnlyLine3D operator *( ReadOnlyLine3D self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.Start * value, self.End * value, self.IsFinite);
    public static ReadOnlyLine3D operator /( ReadOnlyLine3D self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.Start / value, self.End / value, self.IsFinite);
    public static ReadOnlyLine3D operator +( ReadOnlyLine3D self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.Start + value, self.End + value, self.IsFinite);
    public static ReadOnlyLine3D operator -( ReadOnlyLine3D self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.Start - value, self.End - value, self.IsFinite);
    public static ReadOnlyLine3D operator *( ReadOnlyLine3D self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.Start * value, self.End * value, self.IsFinite);
    public static ReadOnlyLine3D operator /( ReadOnlyLine3D self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.Start / value, self.End / value, self.IsFinite);
    public static ReadOnlyLine3D operator +( ReadOnlyLine3D self, int                                              value ) => Create(self.Start + value, self.End + value, self.IsFinite);
    public static ReadOnlyLine3D operator -( ReadOnlyLine3D self, int                                              value ) => Create(self.Start - value, self.End - value, self.IsFinite);
    public static ReadOnlyLine3D operator *( ReadOnlyLine3D self, int                                              value ) => Create(self.Start * value, self.End * value, self.IsFinite);
    public static ReadOnlyLine3D operator /( ReadOnlyLine3D self, int                                              value ) => Create(self.Start / value, self.End / value, self.IsFinite);
    public static ReadOnlyLine3D operator +( ReadOnlyLine3D self, float                                            value ) => Create(self.Start + value, self.End + value, self.IsFinite);
    public static ReadOnlyLine3D operator -( ReadOnlyLine3D self, float                                            value ) => Create(self.Start - value, self.End - value, self.IsFinite);
    public static ReadOnlyLine3D operator *( ReadOnlyLine3D self, float                                            value ) => Create(self.Start * value, self.End * value, self.IsFinite);
    public static ReadOnlyLine3D operator /( ReadOnlyLine3D self, float                                            value ) => Create(self.Start / value, self.End / value, self.IsFinite);
    public static ReadOnlyLine3D operator +( ReadOnlyLine3D self, double                                           value ) => Create(self.Start + value, self.End + value, self.IsFinite);
    public static ReadOnlyLine3D operator -( ReadOnlyLine3D self, double                                           value ) => Create(self.Start - value, self.End - value, self.IsFinite);
    public static ReadOnlyLine3D operator *( ReadOnlyLine3D self, double                                           value ) => Create(self.Start * value, self.End * value, self.IsFinite);
    public static ReadOnlyLine3D operator /( ReadOnlyLine3D self, double                                           value ) => Create(self.Start / value, self.End / value, self.IsFinite);
}
