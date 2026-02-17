using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Slice1.Onion.Application;
using Slice1.Onion.Infrastructure;
using Slice1.Onion.Endpoints;
using Slice1.Onion.Application.Features.Products.Commands;
using Slice1.Onion.Application.Features.Products.Queries;

namespace Slice1.Onion;

public static class Slice1Module
{
    public static IServiceCollection AddSlice1(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<Slice1DbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<CreateProductHandler>();
        services.AddScoped<GetProductsHandler>();
        services.AddScoped<GetProductByIdHandler>();
        
        return services;
    }

    public static IEndpointRouteBuilder MapSlice1Endpoints(this IEndpointRouteBuilder endpoints)
    {
        ProductEndpoints.MapEndpoints(endpoints);
        return endpoints;
    }
}
