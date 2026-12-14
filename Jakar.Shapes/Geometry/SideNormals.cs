// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes;


/// <summary>
/// Unit outward normals of a regular n-gon's sides with no rotation: side i lies between vertices i and i + 1, so its normal
/// points at angle (2i + 1)π / n. Cached so containment tests cost one <see cref="Math.SinCos"/> per call instead of one per side.
/// </summary>
internal static class SideNormals
{
    public const int MAX_SIDES = 16;

    private static readonly (double Cos, double Sin)[][] __table = Build();


    public static ReadOnlySpan<(double Cos, double Sin)> For( int sides ) => __table[sides];


    /// <summary>
    /// Whether the offset (<paramref name="dx"/>, <paramref name="dy"/>) from the centre lies inside, or on, a regular polygon
    /// with the given side count, rotation and apothem.
    /// </summary>
    public static bool Inside( int sides, Radians rotation, double dx, double dy, double apothem )
    {
        // rotate the offset into the polygon's own frame once, then test it against each side's half-plane
        ( double sin, double cos ) = Math.SinCos(rotation.Value);
        double x = dx * cos + dy * sin;
        double y = dy * cos - dx * sin;

        foreach ( ref readonly (double Cos, double Sin) normal in For(sides) )
        {
            if ( x * normal.Cos + y * normal.Sin > apothem ) { return false; }
        }

        return true;
    }


    private static (double Cos, double Sin)[][] Build()
    {
        (double Cos, double Sin)[][] table = new (double Cos, double Sin)[MAX_SIDES + 1][];
        for ( int sides = 0; sides <= MAX_SIDES; sides++ )
        {
            (double Cos, double Sin)[] normals = new (double Cos, double Sin)[sides];
            for ( int i = 0; i < sides; i++ )
            {
                ( double sin, double cos ) = Math.SinCos(( 2 * i + 1 ) * Math.PI / sides);
                normals[i] = ( cos, sin );
            }

            table[sides] = normals;
        }

        return table;
    }
}
