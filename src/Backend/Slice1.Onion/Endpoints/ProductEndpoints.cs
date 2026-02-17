using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Slice1.Onion.Application.Features.Products.Commands;
using Slice1.Onion.Application.Features.Products.Queries;
using Slice1.Onion.Domain;

namespace Slice1.Onion.Endpoints;

public static class ProductEndpoints
{
    public static void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/slice1/products")
            .WithTags("Slice 1 (Onion)");

        group.MapGet("/", async (GetProductsHandler handler) =>
        {
            return Results.Ok(await handler.Handle(new GetProductsQuery()));
        })
        .WithName("GetSlice1Products");

        group.MapGet("/{id}", async (int id, GetProductByIdHandler handler) =>
        {
            var product = await handler.Handle(new GetProductByIdQuery(id));
            return product is not null ? Results.Ok(product) : Results.NotFound();
        })
        .WithName("GetSlice1ProductById");

        group.MapPost("/", async (CreateProductCommand command, CreateProductHandler handler) =>
        {
            var created = await handler.Handle(command);
            return Results.Created($"/api/slice1/products/{created.Id}", created);
        })
        .WithName("CreateSlice1Product");
    }
}
