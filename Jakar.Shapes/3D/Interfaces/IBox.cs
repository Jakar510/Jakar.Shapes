// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes.Interfaces;


/// <summary> An axis-aligned box (cuboid), the 3D counterpart of <see cref="IRectangle{TSelf}"/>. (X, Y, Z) is the minimum corner. </summary>
public interface IBox<TSelf> : IShape3D<TSelf>, IShapeSize3D, IShapeLocation3D
    where TSelf : struct, IBox<TSelf>, IJsonSerializable<TSelf>
{
    [Pure] public abstract static TSelf Create( double x, double y, double z, double width, double height, double depth );


    public static string ToString( ref readonly TSelf self, string? format )
    {
        switch ( format )
        {
            case "json":
            case "JSON":
            case "Json":
                return JsonCodec.ToJson(self);

            case ",":
                return $"{self.X},{self.Y},{self.Z},{self.Width},{self.Height},{self.Depth}";

            case "-":
                return $"{self.X}-{self.Y}-{self.Z}-{self.Width}-{self.Height}-{self.Depth}";

            case EMPTY:
            case null:
            default:
                return $"{typeof(TSelf).Name}<{nameof(self.X)}: {self.X}, {nameof(self.Y)}: {self.Y}, {nameof(self.Z)}: {self.Z}, {nameof(self.Width)}: {self.Width}, {nameof(self.Height)}: {self.Height}, {nameof(self.Depth)}: {self.Depth}>";
        }
    }
}
