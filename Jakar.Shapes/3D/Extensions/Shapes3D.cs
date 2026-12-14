// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes;


public static class Shapes3D
{
    public const double TOLERANCE = 1e-8;


    /// <summary> The JSON for <paramref name="self"/> when <paramref name="format"/> asks for it, otherwise <paramref name="description"/>. </summary>
    public static string Describe<TSelf>( TSelf self, string? format, string description )
        where TSelf : IJsonSerializable<TSelf> => format switch
                                                  {
                                                      "json" or "JSON" or "Json" => JsonCodec.ToJson(self),
                                                      _                          => description
                                                  };


    internal static bool NearlyEqual( double left, double right ) => Math.Abs(left - right) <= TOLERANCE * Math.Max(1.0, Math.Max(Math.Abs(left), Math.Abs(right)));
}
