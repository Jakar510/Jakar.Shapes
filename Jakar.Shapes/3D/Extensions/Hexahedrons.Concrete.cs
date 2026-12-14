// Jakar.Extensions :: Jakar.Shapes
// 12/13/2026

namespace Jakar.Shapes;


/// <summary>
/// Concrete overloads for the eight-corner hexahedra. A generic extension receiver can't be <see langword="in"/>, so these take
/// the shape by reference and win overload resolution over the generic by-value block; no 192-byte copy is made per call.
/// </summary>
public static partial class Hexahedrons
{
    extension( in Cube self )
    {
        public ReadOnlySpan<ReadOnlyPoint3D> Vertices( Span<ReadOnlyPoint3D> destination ) => Core<Cube>.Vertices(ref Unsafe.AsRef(in self), destination);
        public ReadOnlySpan<ReadOnlyLine3D> Edges( Span<ReadOnlyLine3D> destination ) => Core<Cube>.Edges(ref Unsafe.AsRef(in self), destination);
        public double SignedVolume() => Core<Cube>.SignedVolume(ref Unsafe.AsRef(in self));
        public double Volume() => Core<Cube>.Volume(ref Unsafe.AsRef(in self));
        public double SurfaceArea() => Core<Cube>.SurfaceArea(ref Unsafe.AsRef(in self));
        public ReadOnlyPoint3D Centroid() => Core<Cube>.Centroid(ref Unsafe.AsRef(in self));
        public ReadOnlyBox BoundingBox() => Core<Cube>.BoundingBox(ref Unsafe.AsRef(in self));
        public bool IsParallelepiped() => Core<Cube>.IsParallelepiped(ref Unsafe.AsRef(in self));
        public bool IsRhombohedron() => Core<Cube>.IsRhombohedron(ref Unsafe.AsRef(in self));
        public bool IsCuboid() => Core<Cube>.IsCuboid(ref Unsafe.AsRef(in self));
        public bool IsCube() => Core<Cube>.IsCube(ref Unsafe.AsRef(in self));
        public bool IsFrustum() => Core<Cube>.IsFrustum(ref Unsafe.AsRef(in self));
        public bool Contains( in ReadOnlyPoint3D point ) => Core<Cube>.Contains(ref Unsafe.AsRef(in self), in point);
        [Pure] public Cube Scale( double factor ) => Core<Cube>.Scale(ref Unsafe.AsRef(in self), factor);
        [Pure] public Cube Translate( double xOffset, double yOffset, double zOffset ) => Core<Cube>.Translate(ref Unsafe.AsRef(in self), xOffset, yOffset, zOffset);
        [Pure] public Cube Rotate( in Rotation3D rotation ) => Core<Cube>.Rotate(ref Unsafe.AsRef(in self), rotation);
        [Pure] public Cube Rotate( in Rotation3D rotation, in ReadOnlyPoint3D origin ) => Core<Cube>.Rotate(ref Unsafe.AsRef(in self), rotation, in origin);
        [Pure] public Cube Round() => Core<Cube>.Round(ref Unsafe.AsRef(in self));
        [Pure] public Cube Floor() => Core<Cube>.Floor(ref Unsafe.AsRef(in self));
        [Pure] public Cube Abs() => Core<Cube>.Abs(ref Unsafe.AsRef(in self));
        public bool IsFinite() => Core<Cube>.IsFinite(ref Unsafe.AsRef(in self));
        public bool IsInfinity() => Core<Cube>.IsInfinity(ref Unsafe.AsRef(in self));
        public bool IsInteger() => Core<Cube>.IsInteger(ref Unsafe.AsRef(in self));
        public bool IsNaN() => Core<Cube>.IsNaN(ref Unsafe.AsRef(in self));
        public bool IsNegative() => Core<Cube>.IsNegative(ref Unsafe.AsRef(in self));
        public bool IsPositive() => Core<Cube>.IsPositive(ref Unsafe.AsRef(in self));
        public bool IsZero() => Core<Cube>.IsZero(ref Unsafe.AsRef(in self));
        public bool IsValid() => Core<Cube>.IsValid(ref Unsafe.AsRef(in self));
    }


    extension( in Rhombohedron self )
    {
        public ReadOnlySpan<ReadOnlyPoint3D> Vertices( Span<ReadOnlyPoint3D> destination ) => Core<Rhombohedron>.Vertices(ref Unsafe.AsRef(in self), destination);
        public ReadOnlySpan<ReadOnlyLine3D> Edges( Span<ReadOnlyLine3D> destination ) => Core<Rhombohedron>.Edges(ref Unsafe.AsRef(in self), destination);
        public double SignedVolume() => Core<Rhombohedron>.SignedVolume(ref Unsafe.AsRef(in self));
        public double Volume() => Core<Rhombohedron>.Volume(ref Unsafe.AsRef(in self));
        public double SurfaceArea() => Core<Rhombohedron>.SurfaceArea(ref Unsafe.AsRef(in self));
        public ReadOnlyPoint3D Centroid() => Core<Rhombohedron>.Centroid(ref Unsafe.AsRef(in self));
        public ReadOnlyBox BoundingBox() => Core<Rhombohedron>.BoundingBox(ref Unsafe.AsRef(in self));
        public bool IsParallelepiped() => Core<Rhombohedron>.IsParallelepiped(ref Unsafe.AsRef(in self));
        public bool IsRhombohedron() => Core<Rhombohedron>.IsRhombohedron(ref Unsafe.AsRef(in self));
        public bool IsCuboid() => Core<Rhombohedron>.IsCuboid(ref Unsafe.AsRef(in self));
        public bool IsCube() => Core<Rhombohedron>.IsCube(ref Unsafe.AsRef(in self));
        public bool IsFrustum() => Core<Rhombohedron>.IsFrustum(ref Unsafe.AsRef(in self));
        public bool Contains( in ReadOnlyPoint3D point ) => Core<Rhombohedron>.Contains(ref Unsafe.AsRef(in self), in point);
        [Pure] public Rhombohedron Scale( double factor ) => Core<Rhombohedron>.Scale(ref Unsafe.AsRef(in self), factor);
        [Pure] public Rhombohedron Translate( double xOffset, double yOffset, double zOffset ) => Core<Rhombohedron>.Translate(ref Unsafe.AsRef(in self), xOffset, yOffset, zOffset);
        [Pure] public Rhombohedron Rotate( in Rotation3D rotation ) => Core<Rhombohedron>.Rotate(ref Unsafe.AsRef(in self), rotation);
        [Pure] public Rhombohedron Rotate( in Rotation3D rotation, in ReadOnlyPoint3D origin ) => Core<Rhombohedron>.Rotate(ref Unsafe.AsRef(in self), rotation, in origin);
        [Pure] public Rhombohedron Round() => Core<Rhombohedron>.Round(ref Unsafe.AsRef(in self));
        [Pure] public Rhombohedron Floor() => Core<Rhombohedron>.Floor(ref Unsafe.AsRef(in self));
        [Pure] public Rhombohedron Abs() => Core<Rhombohedron>.Abs(ref Unsafe.AsRef(in self));
        public bool IsFinite() => Core<Rhombohedron>.IsFinite(ref Unsafe.AsRef(in self));
        public bool IsInfinity() => Core<Rhombohedron>.IsInfinity(ref Unsafe.AsRef(in self));
        public bool IsInteger() => Core<Rhombohedron>.IsInteger(ref Unsafe.AsRef(in self));
        public bool IsNaN() => Core<Rhombohedron>.IsNaN(ref Unsafe.AsRef(in self));
        public bool IsNegative() => Core<Rhombohedron>.IsNegative(ref Unsafe.AsRef(in self));
        public bool IsPositive() => Core<Rhombohedron>.IsPositive(ref Unsafe.AsRef(in self));
        public bool IsZero() => Core<Rhombohedron>.IsZero(ref Unsafe.AsRef(in self));
        public bool IsValid() => Core<Rhombohedron>.IsValid(ref Unsafe.AsRef(in self));
    }


    extension( in Parallelepiped self )
    {
        public ReadOnlySpan<ReadOnlyPoint3D> Vertices( Span<ReadOnlyPoint3D> destination ) => Core<Parallelepiped>.Vertices(ref Unsafe.AsRef(in self), destination);
        public ReadOnlySpan<ReadOnlyLine3D> Edges( Span<ReadOnlyLine3D> destination ) => Core<Parallelepiped>.Edges(ref Unsafe.AsRef(in self), destination);
        public double SignedVolume() => Core<Parallelepiped>.SignedVolume(ref Unsafe.AsRef(in self));
        public double Volume() => Core<Parallelepiped>.Volume(ref Unsafe.AsRef(in self));
        public double SurfaceArea() => Core<Parallelepiped>.SurfaceArea(ref Unsafe.AsRef(in self));
        public ReadOnlyPoint3D Centroid() => Core<Parallelepiped>.Centroid(ref Unsafe.AsRef(in self));
        public ReadOnlyBox BoundingBox() => Core<Parallelepiped>.BoundingBox(ref Unsafe.AsRef(in self));
        public bool IsParallelepiped() => Core<Parallelepiped>.IsParallelepiped(ref Unsafe.AsRef(in self));
        public bool IsRhombohedron() => Core<Parallelepiped>.IsRhombohedron(ref Unsafe.AsRef(in self));
        public bool IsCuboid() => Core<Parallelepiped>.IsCuboid(ref Unsafe.AsRef(in self));
        public bool IsCube() => Core<Parallelepiped>.IsCube(ref Unsafe.AsRef(in self));
        public bool IsFrustum() => Core<Parallelepiped>.IsFrustum(ref Unsafe.AsRef(in self));
        public bool Contains( in ReadOnlyPoint3D point ) => Core<Parallelepiped>.Contains(ref Unsafe.AsRef(in self), in point);
        [Pure] public Parallelepiped Scale( double factor ) => Core<Parallelepiped>.Scale(ref Unsafe.AsRef(in self), factor);
        [Pure] public Parallelepiped Translate( double xOffset, double yOffset, double zOffset ) => Core<Parallelepiped>.Translate(ref Unsafe.AsRef(in self), xOffset, yOffset, zOffset);
        [Pure] public Parallelepiped Rotate( in Rotation3D rotation ) => Core<Parallelepiped>.Rotate(ref Unsafe.AsRef(in self), rotation);
        [Pure] public Parallelepiped Rotate( in Rotation3D rotation, in ReadOnlyPoint3D origin ) => Core<Parallelepiped>.Rotate(ref Unsafe.AsRef(in self), rotation, in origin);
        [Pure] public Parallelepiped Round() => Core<Parallelepiped>.Round(ref Unsafe.AsRef(in self));
        [Pure] public Parallelepiped Floor() => Core<Parallelepiped>.Floor(ref Unsafe.AsRef(in self));
        [Pure] public Parallelepiped Abs() => Core<Parallelepiped>.Abs(ref Unsafe.AsRef(in self));
        public bool IsFinite() => Core<Parallelepiped>.IsFinite(ref Unsafe.AsRef(in self));
        public bool IsInfinity() => Core<Parallelepiped>.IsInfinity(ref Unsafe.AsRef(in self));
        public bool IsInteger() => Core<Parallelepiped>.IsInteger(ref Unsafe.AsRef(in self));
        public bool IsNaN() => Core<Parallelepiped>.IsNaN(ref Unsafe.AsRef(in self));
        public bool IsNegative() => Core<Parallelepiped>.IsNegative(ref Unsafe.AsRef(in self));
        public bool IsPositive() => Core<Parallelepiped>.IsPositive(ref Unsafe.AsRef(in self));
        public bool IsZero() => Core<Parallelepiped>.IsZero(ref Unsafe.AsRef(in self));
        public bool IsValid() => Core<Parallelepiped>.IsValid(ref Unsafe.AsRef(in self));
    }


    extension( in Frustum self )
    {
        public ReadOnlySpan<ReadOnlyPoint3D> Vertices( Span<ReadOnlyPoint3D> destination ) => Core<Frustum>.Vertices(ref Unsafe.AsRef(in self), destination);
        public ReadOnlySpan<ReadOnlyLine3D> Edges( Span<ReadOnlyLine3D> destination ) => Core<Frustum>.Edges(ref Unsafe.AsRef(in self), destination);
        public double SignedVolume() => Core<Frustum>.SignedVolume(ref Unsafe.AsRef(in self));
        public double Volume() => Core<Frustum>.Volume(ref Unsafe.AsRef(in self));
        public double SurfaceArea() => Core<Frustum>.SurfaceArea(ref Unsafe.AsRef(in self));
        public ReadOnlyPoint3D Centroid() => Core<Frustum>.Centroid(ref Unsafe.AsRef(in self));
        public ReadOnlyBox BoundingBox() => Core<Frustum>.BoundingBox(ref Unsafe.AsRef(in self));
        public bool IsParallelepiped() => Core<Frustum>.IsParallelepiped(ref Unsafe.AsRef(in self));
        public bool IsRhombohedron() => Core<Frustum>.IsRhombohedron(ref Unsafe.AsRef(in self));
        public bool IsCuboid() => Core<Frustum>.IsCuboid(ref Unsafe.AsRef(in self));
        public bool IsCube() => Core<Frustum>.IsCube(ref Unsafe.AsRef(in self));
        public bool IsFrustum() => Core<Frustum>.IsFrustum(ref Unsafe.AsRef(in self));
        public bool Contains( in ReadOnlyPoint3D point ) => Core<Frustum>.Contains(ref Unsafe.AsRef(in self), in point);
        [Pure] public Frustum Scale( double factor ) => Core<Frustum>.Scale(ref Unsafe.AsRef(in self), factor);
        [Pure] public Frustum Translate( double xOffset, double yOffset, double zOffset ) => Core<Frustum>.Translate(ref Unsafe.AsRef(in self), xOffset, yOffset, zOffset);
        [Pure] public Frustum Rotate( in Rotation3D rotation ) => Core<Frustum>.Rotate(ref Unsafe.AsRef(in self), rotation);
        [Pure] public Frustum Rotate( in Rotation3D rotation, in ReadOnlyPoint3D origin ) => Core<Frustum>.Rotate(ref Unsafe.AsRef(in self), rotation, in origin);
        [Pure] public Frustum Round() => Core<Frustum>.Round(ref Unsafe.AsRef(in self));
        [Pure] public Frustum Floor() => Core<Frustum>.Floor(ref Unsafe.AsRef(in self));
        [Pure] public Frustum Abs() => Core<Frustum>.Abs(ref Unsafe.AsRef(in self));
        public bool IsFinite() => Core<Frustum>.IsFinite(ref Unsafe.AsRef(in self));
        public bool IsInfinity() => Core<Frustum>.IsInfinity(ref Unsafe.AsRef(in self));
        public bool IsInteger() => Core<Frustum>.IsInteger(ref Unsafe.AsRef(in self));
        public bool IsNaN() => Core<Frustum>.IsNaN(ref Unsafe.AsRef(in self));
        public bool IsNegative() => Core<Frustum>.IsNegative(ref Unsafe.AsRef(in self));
        public bool IsPositive() => Core<Frustum>.IsPositive(ref Unsafe.AsRef(in self));
        public bool IsZero() => Core<Frustum>.IsZero(ref Unsafe.AsRef(in self));
        public bool IsValid() => Core<Frustum>.IsValid(ref Unsafe.AsRef(in self));
    }

}
