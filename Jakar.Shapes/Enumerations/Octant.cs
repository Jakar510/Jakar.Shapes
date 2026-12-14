// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes;


/// <summary> Which side of each axis a point lies on; the 3D counterpart of <see cref="Quadrant"/>. A coordinate of zero sets neither flag for that axis. </summary>
[Flags]
public enum Octant
{
    None   = 0,
    Bottom = 1,
    Top    = 2,
    Left   = 4,
    Right  = 8,
    Back   = 16,
    Front  = 32,

    TopLeftFront     = Top    | Left  | Front,
    TopRightFront    = Top    | Right | Front,
    BottomLeftFront  = Bottom | Left  | Front,
    BottomRightFront = Bottom | Right | Front,
    TopLeftBack      = Top    | Left  | Back,
    TopRightBack     = Top    | Right | Back,
    BottomLeftBack   = Bottom | Left  | Back,
    BottomRightBack  = Bottom | Right | Back
}
