// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes;


/// <summary> Six-sided padding or margin: a thickness with front and back as well as left, top, right and bottom. </summary>
[DefaultValue(nameof(Zero))]
[JsonModel]
public readonly partial struct ReadOnlyThickness3D( double left, double top, double right, double bottom, double front, double back ) : IThickness3D<ReadOnlyThickness3D>, IMathOperators<ReadOnlyThickness3D>
{
    public static readonly ReadOnlyThickness3D Invalid = new(double.NaN, double.NaN, double.NaN, double.NaN, double.NaN, double.NaN);
    public static readonly ReadOnlyThickness3D Zero    = new(0);
    public static readonly ReadOnlyThickness3D One     = new(1);

    public readonly double Left   = left;
    public readonly double Top    = top;
    public readonly double Right  = right;
    public readonly double Bottom = bottom;
    public readonly double Front  = front;
    public readonly double Back   = back;


    static ref readonly ReadOnlyThickness3D IShape3D<ReadOnlyThickness3D>.Zero    => ref Zero;
    static ref readonly ReadOnlyThickness3D IShape3D<ReadOnlyThickness3D>.One     => ref One;
    static ref readonly ReadOnlyThickness3D IShape3D<ReadOnlyThickness3D>.Invalid => ref Invalid;
    bool IValidator.IsValid => this.IsValid();
    double IThickness3D<ReadOnlyThickness3D>.Left                => Left;
    double IThickness3D<ReadOnlyThickness3D>.Top                 => Top;
    double IThickness3D<ReadOnlyThickness3D>.Right               => Right;
    double IThickness3D<ReadOnlyThickness3D>.Bottom              => Bottom;
    double IThickness3D<ReadOnlyThickness3D>.Front               => Front;
    double IThickness3D<ReadOnlyThickness3D>.Back                => Back;
    [JsonMember(Ignore = true)] public double HorizontalThickness => Left  + Right;
    [JsonMember(Ignore = true)] public double VerticalThickness   => Top   + Bottom;
    [JsonMember(Ignore = true)] public double DepthThickness      => Front + Back;
    [JsonMember(Ignore = true)] public bool   IsEmpty             => Left == 0 && Top == 0 && Right == 0 && Bottom == 0 && Front == 0 && Back == 0;


    public ReadOnlyThickness3D( double uniformSize ) : this(uniformSize, uniformSize, uniformSize, uniformSize, uniformSize, uniformSize) { }

    /// <summary> Splits each total evenly between its two sides. </summary>
    public ReadOnlyThickness3D( double horizontalSize, double verticalSize, double depthSize ) : this(horizontalSize / 2, verticalSize / 2, horizontalSize / 2, verticalSize / 2, depthSize / 2, depthSize / 2) { }


    public static implicit operator ReadOnlyThickness3D( double uniformSize ) => new(uniformSize);
    public static implicit operator ReadOnlyThickness3D( ReadOnlyThickness thickness ) => new(thickness.Left, thickness.Top, thickness.Right, thickness.Bottom, 0, 0);
    public static implicit operator ReadOnlySize3D( ReadOnlyThickness3D thickness ) => new(thickness.HorizontalThickness, thickness.VerticalThickness, thickness.DepthThickness);


    [Pure] public static ReadOnlyThickness3D Create( double left, double top, double right, double bottom, double front, double back ) => new(left, top, right, bottom, front, back);


    public void Deconstruct( out double left, out double top, out double right, out double bottom, out double front, out double back ) => ( left, top, right, bottom, front, back ) = ( Left, Top, Right, Bottom, Front, Back );
    public void Deconstruct( out double horizontal, out double vertical, out double depth ) => ( horizontal, vertical, depth ) = ( HorizontalThickness, VerticalThickness, DepthThickness );


    public int CompareTo( ReadOnlyThickness3D other )
    {
        int c0 = Left.CompareTo(other.Left);
        if ( c0 != 0 ) { return c0; }

        int c1 = Top.CompareTo(other.Top);
        if ( c1 != 0 ) { return c1; }

        int c2 = Right.CompareTo(other.Right);
        if ( c2 != 0 ) { return c2; }

        int c3 = Bottom.CompareTo(other.Bottom);
        if ( c3 != 0 ) { return c3; }

        int c4 = Front.CompareTo(other.Front);
        if ( c4 != 0 ) { return c4; }

        return Back.CompareTo(other.Back);
    }
    public int CompareTo( object? other )
    {
        if ( other is null ) { return 1; }

        return other is ReadOnlyThickness3D x
                   ? CompareTo(x)
                   : throw new ExpectedValueTypeException(other, typeof(ReadOnlyThickness3D));
    }
    public bool   Equals( ReadOnlyThickness3D other ) => Left.Equals(other.Left) && Top.Equals(other.Top) && Right.Equals(other.Right) && Bottom.Equals(other.Bottom) && Front.Equals(other.Front) && Back.Equals(other.Back);
    public override bool   Equals( object? other ) => other is ReadOnlyThickness3D x && Equals(x);
    public override int    GetHashCode()           => HashCode.Combine(Left, Top, Right, Bottom, Front, Back);
    public override string ToString()              => ToString(null, null);
    public string ToString( string? format, IFormatProvider? formatProvider ) => IThickness3D<ReadOnlyThickness3D>.ToString(in this, format);


    public static bool operator ==( ReadOnlyThickness3D? left, ReadOnlyThickness3D? right ) => Nullable.Equals(left, right);
    public static bool operator ==( ReadOnlyThickness3D  left, ReadOnlyThickness3D  right ) => EqualityComparer<ReadOnlyThickness3D>.Default.Equals(left, right);
    public static bool operator !=( ReadOnlyThickness3D? left, ReadOnlyThickness3D? right ) => !Nullable.Equals(left, right);
    public static bool operator !=( ReadOnlyThickness3D  left, ReadOnlyThickness3D  right ) => !EqualityComparer<ReadOnlyThickness3D>.Default.Equals(left, right);
    public static bool operator >( ReadOnlyThickness3D  left, ReadOnlyThickness3D  right ) => Comparer<ReadOnlyThickness3D>.Default.Compare(left, right) > 0;
    public static bool operator >=( ReadOnlyThickness3D  left, ReadOnlyThickness3D  right ) => Comparer<ReadOnlyThickness3D>.Default.Compare(left, right) >= 0;
    public static bool operator <( ReadOnlyThickness3D  left, ReadOnlyThickness3D  right ) => Comparer<ReadOnlyThickness3D>.Default.Compare(left, right) < 0;
    public static bool operator <=( ReadOnlyThickness3D  left, ReadOnlyThickness3D  right ) => Comparer<ReadOnlyThickness3D>.Default.Compare(left, right) <= 0;

    public static ReadOnlyThickness3D operator +( ReadOnlyThickness3D self, ReadOnlyThickness3D                              value ) => Create(self.Left + value.Left, self.Top + value.Top, self.Right + value.Right, self.Bottom + value.Bottom, self.Front + value.Front, self.Back + value.Back);
    public static ReadOnlyThickness3D operator -( ReadOnlyThickness3D self, ReadOnlyThickness3D                              value ) => Create(self.Left - value.Left, self.Top - value.Top, self.Right - value.Right, self.Bottom - value.Bottom, self.Front - value.Front, self.Back - value.Back);
    public static ReadOnlyThickness3D operator *( ReadOnlyThickness3D self, ReadOnlyThickness3D                              value ) => Create(self.Left * value.Left, self.Top * value.Top, self.Right * value.Right, self.Bottom * value.Bottom, self.Front * value.Front, self.Back * value.Back);
    public static ReadOnlyThickness3D operator /( ReadOnlyThickness3D self, ReadOnlyThickness3D                              value ) => Create(self.Left / value.Left, self.Top / value.Top, self.Right / value.Right, self.Bottom / value.Bottom, self.Front / value.Front, self.Back / value.Back);
    public static ReadOnlyThickness3D operator +( ReadOnlyThickness3D self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.Left + value.xOffset, self.Top + value.yOffset, self.Right + value.xOffset, self.Bottom + value.yOffset, self.Front + value.zOffset, self.Back + value.zOffset);
    public static ReadOnlyThickness3D operator -( ReadOnlyThickness3D self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.Left - value.xOffset, self.Top - value.yOffset, self.Right - value.xOffset, self.Bottom - value.yOffset, self.Front - value.zOffset, self.Back - value.zOffset);
    public static ReadOnlyThickness3D operator *( ReadOnlyThickness3D self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.Left * value.xOffset, self.Top * value.yOffset, self.Right * value.xOffset, self.Bottom * value.yOffset, self.Front * value.zOffset, self.Back * value.zOffset);
    public static ReadOnlyThickness3D operator /( ReadOnlyThickness3D self, (int xOffset, int yOffset, int zOffset)          value ) => Create(self.Left / value.xOffset, self.Top / value.yOffset, self.Right / value.xOffset, self.Bottom / value.yOffset, self.Front / value.zOffset, self.Back / value.zOffset);
    public static ReadOnlyThickness3D operator +( ReadOnlyThickness3D self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.Left + value.xOffset, self.Top + value.yOffset, self.Right + value.xOffset, self.Bottom + value.yOffset, self.Front + value.zOffset, self.Back + value.zOffset);
    public static ReadOnlyThickness3D operator -( ReadOnlyThickness3D self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.Left - value.xOffset, self.Top - value.yOffset, self.Right - value.xOffset, self.Bottom - value.yOffset, self.Front - value.zOffset, self.Back - value.zOffset);
    public static ReadOnlyThickness3D operator *( ReadOnlyThickness3D self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.Left * value.xOffset, self.Top * value.yOffset, self.Right * value.xOffset, self.Bottom * value.yOffset, self.Front * value.zOffset, self.Back * value.zOffset);
    public static ReadOnlyThickness3D operator /( ReadOnlyThickness3D self, (float xOffset, float yOffset, float zOffset)    value ) => Create(self.Left / value.xOffset, self.Top / value.yOffset, self.Right / value.xOffset, self.Bottom / value.yOffset, self.Front / value.zOffset, self.Back / value.zOffset);
    public static ReadOnlyThickness3D operator +( ReadOnlyThickness3D self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.Left + value.xOffset, self.Top + value.yOffset, self.Right + value.xOffset, self.Bottom + value.yOffset, self.Front + value.zOffset, self.Back + value.zOffset);
    public static ReadOnlyThickness3D operator -( ReadOnlyThickness3D self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.Left - value.xOffset, self.Top - value.yOffset, self.Right - value.xOffset, self.Bottom - value.yOffset, self.Front - value.zOffset, self.Back - value.zOffset);
    public static ReadOnlyThickness3D operator *( ReadOnlyThickness3D self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.Left * value.xOffset, self.Top * value.yOffset, self.Right * value.xOffset, self.Bottom * value.yOffset, self.Front * value.zOffset, self.Back * value.zOffset);
    public static ReadOnlyThickness3D operator /( ReadOnlyThickness3D self, (double xOffset, double yOffset, double zOffset) value ) => Create(self.Left / value.xOffset, self.Top / value.yOffset, self.Right / value.xOffset, self.Bottom / value.yOffset, self.Front / value.zOffset, self.Back / value.zOffset);
    public static ReadOnlyThickness3D operator +( ReadOnlyThickness3D self, int                                              value ) => Create(self.Left + value, self.Top + value, self.Right + value, self.Bottom + value, self.Front + value, self.Back + value);
    public static ReadOnlyThickness3D operator -( ReadOnlyThickness3D self, int                                              value ) => Create(self.Left - value, self.Top - value, self.Right - value, self.Bottom - value, self.Front - value, self.Back - value);
    public static ReadOnlyThickness3D operator *( ReadOnlyThickness3D self, int                                              value ) => Create(self.Left * value, self.Top * value, self.Right * value, self.Bottom * value, self.Front * value, self.Back * value);
    public static ReadOnlyThickness3D operator /( ReadOnlyThickness3D self, int                                              value ) => Create(self.Left / value, self.Top / value, self.Right / value, self.Bottom / value, self.Front / value, self.Back / value);
    public static ReadOnlyThickness3D operator +( ReadOnlyThickness3D self, float                                            value ) => Create(self.Left + value, self.Top + value, self.Right + value, self.Bottom + value, self.Front + value, self.Back + value);
    public static ReadOnlyThickness3D operator -( ReadOnlyThickness3D self, float                                            value ) => Create(self.Left - value, self.Top - value, self.Right - value, self.Bottom - value, self.Front - value, self.Back - value);
    public static ReadOnlyThickness3D operator *( ReadOnlyThickness3D self, float                                            value ) => Create(self.Left * value, self.Top * value, self.Right * value, self.Bottom * value, self.Front * value, self.Back * value);
    public static ReadOnlyThickness3D operator /( ReadOnlyThickness3D self, float                                            value ) => Create(self.Left / value, self.Top / value, self.Right / value, self.Bottom / value, self.Front / value, self.Back / value);
    public static ReadOnlyThickness3D operator +( ReadOnlyThickness3D self, double                                           value ) => Create(self.Left + value, self.Top + value, self.Right + value, self.Bottom + value, self.Front + value, self.Back + value);
    public static ReadOnlyThickness3D operator -( ReadOnlyThickness3D self, double                                           value ) => Create(self.Left - value, self.Top - value, self.Right - value, self.Bottom - value, self.Front - value, self.Back - value);
    public static ReadOnlyThickness3D operator *( ReadOnlyThickness3D self, double                                           value ) => Create(self.Left * value, self.Top * value, self.Right * value, self.Bottom * value, self.Front * value, self.Back * value);
    public static ReadOnlyThickness3D operator /( ReadOnlyThickness3D self, double                                           value ) => Create(self.Left / value, self.Top / value, self.Right / value, self.Bottom / value, self.Front / value, self.Back / value);
}
