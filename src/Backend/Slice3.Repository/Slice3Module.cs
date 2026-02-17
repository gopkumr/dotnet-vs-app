using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Slice3.Repository.Data;
using Slice3.Repository.Repositories;
using Slice3.Repository.Endpoints;

namespace Slice3.Repository;

public static class Slice3Module
{
    public static IServiceCollection AddSlice3(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<Slice3DbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<ICustomerRepository, CustomerRepository>();
        
        return services;
    }

    public static IEndpointRouteBuilder MapSlice3Endpoints(this IEndpointRouteBuilder endpoints)
    {
        CustomerEndpoints.MapEndpoints(endpoints);
        return endpoints;
    }
}
