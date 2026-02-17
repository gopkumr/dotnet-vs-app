using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Slice3.Repository.Repositories;
using Slice3.Repository.Domain;

namespace Slice3.Repository.Endpoints;

public static class CustomerEndpoints
{
    public static void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/slice3/customers")
            .WithTags("Slice 3 (Repository)");

        group.MapGet("/", async (ICustomerRepository repo) =>
        {
            return Results.Ok(await repo.GetAllAsync());
        })
        .WithName("GetSlice3Customers");

        group.MapGet("/{id}", async (int id, ICustomerRepository repo) =>
        {
            var customer = await repo.GetByIdAsync(id);
            return customer is not null ? Results.Ok(customer) : Results.NotFound();
        })
        .WithName("GetSlice3CustomerById");

        group.MapPost("/", async (Customer customer, ICustomerRepository repo) =>
        {
            var created = await repo.CreateAsync(customer);
            return Results.Created($"/api/slice3/customers/{created.Id}", created);
        })
        .WithName("CreateSlice3Customer");
    }
}
