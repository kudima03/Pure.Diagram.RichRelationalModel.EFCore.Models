using System.Collections;
using Pure.Primitives.Abstractions.Char;
using Pure.Primitives.Abstractions.String;

namespace Pure.Diagram.RichRelationalModel.EFCore.Models.Tests;

internal sealed record PlainString : IString
{
    public string TextValue => string.Empty;

    public IEnumerator<IChar> GetEnumerator()
    {
        return Enumerable.Empty<IChar>().GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
