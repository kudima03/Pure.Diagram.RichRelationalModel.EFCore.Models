using Pure.Primitives.Abstractions.Guid;
using Pure.Primitives.Abstractions.String;
using Guid = Pure.Primitives.Guid.Guid;
using String = Pure.Primitives.String.String;

namespace Pure.Diagram.RichRelationalModel.EFCore.Models.Tests;

public sealed class DiagramTypeEFCoreModelTests
{
    [Fact]
    public void ConstructorSetsId()
    {
        IGuid id = new Guid(System.Guid.NewGuid());
        IString name = new String("TestType");

        DiagramTypeEFCoreModel model = new DiagramTypeEFCoreModel(id, name);

        Assert.Equal(id.GuidValue, model.Id.GuidValue);
    }

    [Fact]
    public void ConstructorSetsName()
    {
        IGuid id = new Guid(System.Guid.NewGuid());
        IString name = new String("TestType");

        DiagramTypeEFCoreModel model = new DiagramTypeEFCoreModel(id, name);

        Assert.Equal(name.TextValue, model.Name.TextValue);
    }

    [Fact]
    public void ThrowExceptionOnEquals()
    {
        DiagramTypeEFCoreModel model = new DiagramTypeEFCoreModel(
            new PlainGuid(),
            new PlainString()
        );
        DiagramTypeEFCoreModel other = new DiagramTypeEFCoreModel(
            new PlainGuid(),
            new PlainString()
        );

        _ = Assert.Throws<NotSupportedException>(() => model.Equals(other));
    }

    [Fact]
    public void ThrowExceptionOnEqualsWithAnotherType()
    {
        DiagramTypeEFCoreModel model = new DiagramTypeEFCoreModel(
            new PlainGuid(),
            new PlainString()
        );

        _ = Assert.Throws<NotSupportedException>(() => model.Equals(new object()));
    }

    [Fact]
    public void ThrowExceptionOnGetHashCode()
    {
        DiagramTypeEFCoreModel model = new DiagramTypeEFCoreModel(
            new PlainGuid(),
            new PlainString()
        );

        _ = Assert.Throws<NotSupportedException>(() => model.GetHashCode());
    }

    [Fact]
    public void ThrowExceptionOnToString()
    {
        DiagramTypeEFCoreModel model = new DiagramTypeEFCoreModel(
            new PlainGuid(),
            new PlainString()
        );

        _ = Assert.Throws<NotSupportedException>(model.ToString);
    }
}
