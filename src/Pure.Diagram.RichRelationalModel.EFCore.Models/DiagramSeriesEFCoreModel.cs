using Pure.Diagram.RichRelationalModel.Abstractions;
using Pure.Primitives.Abstractions.Guid;
using Pure.Primitives.Abstractions.String;

namespace Pure.Diagram.RichRelationalModel.EFCore.Models;

public sealed record DiagramSeriesEFCoreModel : IDiagramSeriesRichRelationalModel
{
    public DiagramSeriesEFCoreModel(
        IGuid id,
        IString label,
        IString source,
        IGuid diagramId,
        IString color
    )
    {
        Id = id;
        Label = label;
        Source = source;
        DiagramId = diagramId;
        Color = color;
    }

    public IGuid Id { get; }

    public IString Label { get; }

    public IString Source { get; }

    public IString Color { get; }

    public IGuid DiagramId { get; }

    public bool Equals(DiagramSeriesEFCoreModel? other)
    {
        throw new NotSupportedException();
    }

    public override int GetHashCode()
    {
        throw new NotSupportedException();
    }

    public override string ToString()
    {
        throw new NotSupportedException();
    }
}
