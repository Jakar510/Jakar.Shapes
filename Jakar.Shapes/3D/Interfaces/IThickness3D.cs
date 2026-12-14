// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes.Interfaces;


/// <summary> Six-sided padding or margin: <see cref="IThickness{TSelf}"/> plus <see cref="Front"/> and <see cref="Back"/>. </summary>
public interface IThickness3D<TSelf> : IShape3D<TSelf>
    where TSelf : struct, IThickness3D<TSelf>
{
    public double Back                { get; }
    public double Bottom              { get; }
    public double DepthThickness      { get; }
    public double Front               { get; }
    public double HorizontalThickness { get; }
    public double Left                { get; }
    public double Right               { get; }
    public double Top                 { get; }
    public double VerticalThickness   { get; }


    public static string ToString( ref readonly TSelf self, string? format )
    {
        switch ( format )
        {
            case "json":
            case "JSON":
            case "Json":
                return JsonCodec.ToJson(self);

            case ",":
                return $"{self.Left},{self.Top},{self.Right},{self.Bottom},{self.Front},{self.Back}";

            case "-":
                return $"{self.Left}-{self.Top}-{self.Right}-{self.Bottom}-{self.Front}-{self.Back}";

            case EMPTY:
            case null:
            default:
                return $"{typeof(TSelf).Name}<{nameof(self.Left)}: {self.Left}, {nameof(self.Top)}: {self.Top}, {nameof(self.Right)}: {self.Right}, {nameof(self.Bottom)}: {self.Bottom}, {nameof(self.Front)}: {self.Front}, {nameof(self.Back)}: {self.Back}>";
        }
    }
}
