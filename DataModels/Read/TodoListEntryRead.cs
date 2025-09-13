using System.Collections.Immutable;

public record TodoListEntryRead
{
    public int Id { get; init; }
    public required string Title { get; init; }
}
