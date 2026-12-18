using Pure.Primitives.Abstractions.Guid;

namespace Pure.Diagram.RichRelationalModel.EFCore.Models.Tests;

internal sealed record PlainGuid : IGuid
{
    public Guid GuidValue => Guid.Empty;
}
