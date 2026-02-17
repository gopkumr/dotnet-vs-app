using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Slice2.Services.Services;
using Slice2.Services.Endpoints;

namespace Slice2.Services;

public static class Slice2Module
{
    public static IServiceCollection AddSlice2(this IServiceCollection services, string baseAddress)
    {
        services.AddHttpClient<JsonPlaceholderClient>(client =>
        {
            client.BaseAddress = new Uri(baseAddress);
        });

        return services;
    }

    public static IEndpointRouteBuilder MapSlice2Endpoints(this IEndpointRouteBuilder endpoints)
    {
        TodoEndpoints.MapEndpoints(endpoints);
        return endpoints;
    }
}
