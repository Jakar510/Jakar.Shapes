// Jakar.Extensions :: Jakar.Shapes.Tests
// 12/13/2026

namespace Jakar.Shapes.Tests;


/// <summary> Guards against the 2D bugs fixed on 12/13/2026. </summary>
[TestFixture]
public sealed class Regression2D_Tests : Assert
{
    [Test] public void ReadOnlySize_EqualityComparesWidth()
    {
        Assert.That(new ReadOnlySize(1, 5), Is.Not.EqualTo(new ReadOnlySize(2, 5)));
        Assert.That(new ReadOnlySize(1, 5) == new ReadOnlySize(1, 5), Is.True);
        Assert.That(new ReadOnlySize(1, 5).GetHashCode(), Is.Not.EqualTo(new ReadOnlySize(2, 5).GetHashCode()));
    }

    [Test] public void Size_PortraitAndLandscape()
    {
        ReadOnlySize tall = new(2, 4), wide = new(4, 2), square = new(3, 3);
        Assert.That(tall.IsPortrait(),    Is.True);
        Assert.That(tall.IsLandscape(),   Is.False);
        Assert.That(wide.IsPortrait(),    Is.False);
        Assert.That(wide.IsLandscape(),   Is.True);
        Assert.That(square.IsPortrait(),  Is.False);
        Assert.That(square.IsLandscape(), Is.False);
    }

    [Test] public void Rectangle_CenterIsMidpointOfItsBounds()
    {
        ReadOnlyRectangle rect = new(10, 20, 4, 6);
        Assert.That(rect.Center(),   Is.EqualTo(new ReadOnlyPoint(12, 23)));
        Assert.That(rect.Centroid(), Is.EqualTo(new ReadOnlyPoint(12, 23)));
        Assert.That(rect.Scale(2),   Is.EqualTo(new ReadOnlyRectangle(8, 17, 8, 12)), "Scale grows about the centre");
    }

    [Test] public void Line_CenterKeepsAxesInOrder() => Assert.That(new ReadOnlyLine(new ReadOnlyPoint(0, 10), new ReadOnlyPoint(4, 20)).Center(), Is.EqualTo(new ReadOnlyPoint(2, 15)));
}
