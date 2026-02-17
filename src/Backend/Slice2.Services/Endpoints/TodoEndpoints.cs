using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Slice2.Services.Services;
using Slice2.Services.Models;

namespace Slice2.Services.Endpoints;

public static class TodoEndpoints
{
    public static void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/slice2/todos")
            .WithTags("Slice 2 (External Services)");

        group.MapGet("/", async (JsonPlaceholderClient client) =>
        {
            return Results.Ok(await client.GetTodosAsync());
        })
        .WithName("GetExternalTodos");

        group.MapGet("/{id}", async (int id, JsonPlaceholderClient client) =>
        {
            var todo = await client.GetTodoByIdAsync(id);
            return todo is not null ? Results.Ok(todo) : Results.NotFound();
        })
        .WithName("GetExternalTodoById");
    }
}
