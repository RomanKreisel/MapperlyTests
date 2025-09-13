using System.Collections.Frozen;
using System.Collections.Immutable;

public record TodoRead
{
    public required string Title { get; init; }
    public DateOnly? DueBy { get; init; }
    public bool IsComplete { get; init; } = false;
    public IReadOnlyCollection<Author> Authors { get; init; } = [];

    public record Author
    {
        public required string FirstName { get; init; }
        public required string LastName { get; init; }
    }
}
