using System.Collections.Immutable;

namespace RomanKreisel.MapperlyTestsAot.DataModels.Internal;

public record TodoInternal
{
    public int Id { get; init; }
    public required string Title { get; init; }
    public DateOnly? DueBy { get; init; }
    public bool IsComplete { get; init; } = false;
    public IReadOnlyCollection<Author> Authors { get; init; } = [];

    public record Author
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
    }
}

