using Domain.Interfaces;

namespace Domain;

public record FilterItemDto : ITreeItem
{
    public required string Title { get; init; }
    public List<ITreeItem> Children { get; init; } = [];
}
