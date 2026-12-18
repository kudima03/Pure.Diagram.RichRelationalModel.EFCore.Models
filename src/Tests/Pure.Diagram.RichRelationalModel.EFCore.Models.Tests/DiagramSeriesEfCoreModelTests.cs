using Pure.Primitives.Abstractions.Guid;
using Pure.Primitives.Abstractions.String;
using Guid = Pure.Primitives.Guid.Guid;
using String = Pure.Primitives.String.String;

namespace Pure.Diagram.RichRelationalModel.EFCore.Models.Tests;

public sealed class DiagramSeriesEfCoreModelTests
{
    [Fact]
    public void ConstructorSetsId()
    {
        IGuid id = new Guid(System.Guid.NewGuid());
        IString label = new String("Label");
        IString source = new String("Source");
        IGuid diagramId = new Guid(System.Guid.NewGuid());
        IString color = new String("#1F77B4");

        DiagramSeriesEFCoreModel model = new DiagramSeriesEFCoreModel(
            id,
            label,
            source,
            diagramId,
            color
        );

        Assert.Equal(id.GuidValue, model.Id.GuidValue);
    }

    [Fact]
    public void ConstructorSetsLabel()
    {
        IGuid id = new Guid(System.Guid.NewGuid());
        IString label = new String("Label");
        IString source = new String("Source");
        IGuid diagramId = new Guid(System.Guid.NewGuid());
        IString color = new String("#1F77B4");

        DiagramSeriesEFCoreModel model = new DiagramSeriesEFCoreModel(
            id,
            label,
            source,
            diagramId,
            color
        );

        Assert.Equal(label.TextValue, model.Label.TextValue);
    }

    [Fact]
    public void ConstructorSetsSource()
    {
        IGuid id = new Guid(System.Guid.NewGuid());
        IString label = new String("Label");
        IString source = new String("Source");
        IGuid diagramId = new Guid(System.Guid.NewGuid());
        IString color = new String("#1F77B4");

        DiagramSeriesEFCoreModel model = new DiagramSeriesEFCoreModel(
            id,
            label,
            source,
            diagramId,
            color
        );

        Assert.Equal(source.TextValue, model.Source.TextValue);
    }

    [Fact]
    public void ConstructorSetsColor()
    {
        IGuid id = new Guid(System.Guid.NewGuid());
        IString label = new String("Label");
        IString source = new String("Source");
        IGuid diagramId = new Guid(System.Guid.NewGuid());
        IString color = new String("#1F77B4");

        DiagramSeriesEFCoreModel model = new DiagramSeriesEFCoreModel(
            id,
            label,
            source,
            diagramId,
            color
        );

        Assert.Equal(color.TextValue, model.Color.TextValue);
    }

    [Fact]
    public void ConstructorSetsDiagramId()
    {
        IGuid id = new Guid(System.Guid.NewGuid());
        IString label = new String("Label");
        IString source = new String("Source");
        IGuid diagramId = new Guid(System.Guid.NewGuid());
        IString color = new String("#1F77B4");

        DiagramSeriesEFCoreModel model = new DiagramSeriesEFCoreModel(
            id,
            label,
            source,
            diagramId,
            color
        );

        Assert.Equal(diagramId.GuidValue, model.DiagramId.GuidValue);
    }

    [Fact]
    public void ThrowExceptionOnEquals()
    {
        DiagramSeriesEFCoreModel model = new DiagramSeriesEFCoreModel(
            new PlainGuid(),
            new PlainString(),
            new PlainString(),
            new PlainGuid(),
            new PlainString()
        );
        DiagramSeriesEFCoreModel other = new DiagramSeriesEFCoreModel(
            new PlainGuid(),
            new PlainString(),
            new PlainString(),
            new PlainGuid(),
            new PlainString()
        );

        _ = Assert.Throws<NotSupportedException>(() => model.Equals(other));
    }

    [Fact]
    public void ThrowExceptionOnEqualsWithAnotherType()
    {
        DiagramSeriesEFCoreModel model = new DiagramSeriesEFCoreModel(
            new PlainGuid(),
            new PlainString(),
            new PlainString(),
            new PlainGuid(),
            new PlainString()
        );

        _ = Assert.Throws<NotSupportedException>(() => model.Equals(new object()));
    }

    [Fact]
    public void ThrowExceptionOnGetHashCode()
    {
        DiagramSeriesEFCoreModel model = new DiagramSeriesEFCoreModel(
            new PlainGuid(),
            new PlainString(),
            new PlainString(),
            new PlainGuid(),
            new PlainString()
        );

        _ = Assert.Throws<NotSupportedException>(() => model.GetHashCode());
    }

    [Fact]
    public void ThrowExceptionOnToString()
    {
        DiagramSeriesEFCoreModel model = new DiagramSeriesEFCoreModel(
            new PlainGuid(),
            new PlainString(),
            new PlainString(),
            new PlainGuid(),
            new PlainString()
        );

        _ = Assert.Throws<NotSupportedException>(model.ToString);
    }
}
