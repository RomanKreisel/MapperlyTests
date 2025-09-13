using System.Collections.Immutable;
using Riok.Mapperly.Abstractions;
using RomanKreisel.MapperlyTestsAot.DataModels.Internal;

[Mapper(UseDeepCloning = true)]
public partial class TodoMapper
{
    [MapperIgnoreSource(nameof(TodoInternal.Id))]
    public partial TodoRead ToRead(TodoInternal todo);

    [MapperIgnoreSource(nameof(TodoInternal.Authors))]
    [MapperIgnoreSource(nameof(TodoInternal.DueBy))]
    [MapperIgnoreSource(nameof(TodoInternal.IsComplete))]
    public partial TodoListEntryRead ToListEntryRead(TodoInternal todo);

    public ImmutableArray<TodoListEntryRead> ToListRead(IReadOnlyCollection<TodoInternal> todos)
    {
        return todos.Select(ToListEntryRead).ToImmutableArray();
    }
}