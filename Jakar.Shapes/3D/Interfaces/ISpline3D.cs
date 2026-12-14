// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

using ZLinq;
using ZLinq.Linq;



namespace Jakar.Shapes.Interfaces;


public interface ISpline3D<TSelf> : IShape3D<TSelf>, IStructuralComparable<TSelf>, IValueEnumerable<FromArray<ReadOnlyPoint3D>, ReadOnlyPoint3D>
    where TSelf : struct, ISpline3D<TSelf>, IJsonSerializable<TSelf>
{
    public ref readonly ReadOnlyPoint3D this[ int   index ] { get; }
    public ref readonly ReadOnlyPoint3D this[ Index index ] { get; }
    public Spline3D this[ Range                     index ] { [Pure] get; }
    public             int                           Length { get; }
    protected internal ReadOnlySpan<ReadOnlyPoint3D> Points { get; }


    [Pure] public abstract static TSelf Create( params ReadOnlyPoint3D[]? points );
    [Pure] public                 TSelf Round();
    [Pure] public                 TSelf Floor();


    public abstract static implicit operator TSelf( ReadOnlyPoint3D[]? points );
}
