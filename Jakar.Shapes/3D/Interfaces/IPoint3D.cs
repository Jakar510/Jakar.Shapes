// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes.Interfaces;


public interface IPoint3D<TSelf> : IShape3D<TSelf>, IShapeLocation3D
    where TSelf : struct, IPoint3D<TSelf>, IJsonSerializable<TSelf>, IEqualComparable<TSelf>
{
    [Pure] public abstract static TSelf Create( double x, double y, double z );


    public static string ToString( ref readonly TSelf self, string? format )
    {
        switch ( format )
        {
            case "json":
            case "JSON":
            case "Json":
                return JsonCodec.ToJson(self);

            case ",":
                return $"{self.X},{self.Y},{self.Z}";

            case "-":
                return $"{self.X}-{self.Y}-{self.Z}";

            case EMPTY:
            case null:
            default:
                return $"{typeof(TSelf).Name}<{nameof(X)}: {self.X}, {nameof(Y)}: {self.Y}, {nameof(Z)}: {self.Z}>";
        }
    }
}
