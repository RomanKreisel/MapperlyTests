using System.Collections.Immutable;
using System.Text.Json.Serialization;
using RomanKreisel.MapperlyTestsAot.DataModels.Internal;

var builder = WebApplication.CreateSlimBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    //options.SerializerOptions.TypeInfoResolverChain.Insert(0, TodoReadSourceGenerationContext.Default);
    options.SerializerOptions.TypeInfoResolverChain.Insert(0, AppJsonSourceGeneratorContext.Default);
});



var app = builder.Build();

var sampleTodos = new TodoInternal[] {
    new(){Id=1, Title="Walk the dog", Authors=[new(){ FirstName="Roman", LastName ="Kreisel"}, new(){FirstName="Nadine", LastName="Kreisel"}] },
    new(){Id=2, Title="Do the dishes", DueBy=DateOnly.FromDateTime(DateTime.Now) },
    new(){Id=3, Title="Do the laundry", DueBy=DateOnly.FromDateTime(DateTime.Now.AddDays(1)) },
    new(){Id=4, Title="Clean the bathroom" },
    new(){Id=5, Title="Clean the car", DueBy=DateOnly.FromDateTime(DateTime.Now.AddDays(2)), IsComplete=true },
};

var todosApi = app.MapGroup("/todos");
todosApi.MapGet("/", () =>
    {
        var myMapper = new TodoMapper();

        return Results.Ok(
            myMapper.ToListRead(sampleTodos)
            );
    });
todosApi.MapGet("/{id}", (int id) =>
{
    var myTodo = sampleTodos.FirstOrDefault(a => a.Id == id);
    if (myTodo is not { } todo)
    {
        return Results.NotFound();
    }
    var myMapper = new TodoMapper();
    var readModel = myMapper.ToRead(todo);
    /*
    var readModel =    new TodoRead
    {
        Title = todo.Title,
        DueBy = todo.DueBy,
        IsComplete = todo.IsComplete
    };
    */
    return Results.Ok(readModel);
});


app.Run();



[JsonSourceGenerationOptions(WriteIndented = false)]
[JsonSerializable(typeof(TodoRead))]
[JsonSerializable(typeof(ImmutableArray<TodoListEntryRead>))]
internal partial class AppJsonSourceGeneratorContext : JsonSerializerContext
{
}