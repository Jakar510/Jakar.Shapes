// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes.Interfaces;


/// <summary>
/// The 3D counterpart of <see cref="IShape{TSelf}"/>: the same sentinels and scalar operators, with
/// <c>(xOffset, yOffset, zOffset)</c> tuples in place of the 2D pairs.
/// </summary>
public interface IShape3D<TSelf> : IValidator, IFormattable, IJsonSerializable<TSelf>, IEqualComparable<TSelf>
    where TSelf : IShape3D<TSelf>
{
    public abstract static ref readonly TSelf Invalid { get; }
    public abstract static ref readonly TSelf One     { get; }
    public abstract static ref readonly TSelf Zero    { get; }


    public abstract static TSelf operator +( in TSelf self, int                                               other );
    public abstract static TSelf operator +( in TSelf self, float                                             other );
    public abstract static TSelf operator +( in TSelf self, double                                            other );
    public abstract static TSelf operator -( in TSelf self, int                                               other );
    public abstract static TSelf operator -( in TSelf self, float                                             other );
    public abstract static TSelf operator -( in TSelf self, double                                            other );
    public abstract static TSelf operator *( in TSelf self, int                                               other );
    public abstract static TSelf operator *( in TSelf self, float                                             other );
    public abstract static TSelf operator *( in TSelf self, double                                            other );
    public abstract static TSelf operator /( in TSelf self, int                                               other );
    public abstract static TSelf operator /( in TSelf self, float                                             other );
    public abstract static TSelf operator /( in TSelf self, double                                            other );
    public abstract static TSelf operator +( in TSelf self, (int xOffset, int yOffset, int zOffset)          other );
    public abstract static TSelf operator +( in TSelf self, (float xOffset, float yOffset, float zOffset)    other );
    public abstract static TSelf operator +( in TSelf self, (double xOffset, double yOffset, double zOffset) other );
    public abstract static TSelf operator -( in TSelf self, (int xOffset, int yOffset, int zOffset)          other );
    public abstract static TSelf operator -( in TSelf self, (float xOffset, float yOffset, float zOffset)    other );
    public abstract static TSelf operator -( in TSelf self, (double xOffset, double yOffset, double zOffset) other );
    public abstract static TSelf operator *( in TSelf self, (int xOffset, int yOffset, int zOffset)          other );
    public abstract static TSelf operator *( in TSelf self, (float xOffset, float yOffset, float zOffset)    other );
    public abstract static TSelf operator *( in TSelf self, (double xOffset, double yOffset, double zOffset) other );
    public abstract static TSelf operator /( in TSelf self, (int xOffset, int yOffset, int zOffset)          other );
    public abstract static TSelf operator /( in TSelf self, (float xOffset, float yOffset, float zOffset)    other );
    public abstract static TSelf operator /( in TSelf self, (double xOffset, double yOffset, double zOffset) other );
}



public interface IShapeSize3D
{
    public double         Depth  { get; }
    public double         Height { get; }
    public ReadOnlySize3D Size   { get; }
    public double         Width  { get; }
}



public interface IShapeLocation3D
{
    public ReadOnlyPoint3D Location { get; }
    public double          X        { get; }
    public double          Y        { get; }
    public double          Z        { get; }
}
