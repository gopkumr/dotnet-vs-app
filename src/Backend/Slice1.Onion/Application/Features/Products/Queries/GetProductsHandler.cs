using DotnetVS.SharedKernel.Abstractions;
using Microsoft.EntityFrameworkCore;
using Slice1.Onion.Domain;
using Slice1.Onion.Infrastructure;

namespace Slice1.Onion.Application.Features.Products.Queries;

public class GetProductsHandler : IQueryHandler<GetProductsQuery, List<Product>>
{
    private readonly Slice1DbContext _context;

    public GetProductsHandler(Slice1DbContext context)
    {
        _context = context;
    }

    public async Task<List<Product>> Handle(GetProductsQuery query, CancellationToken cancellationToken = default)
    {
        return await _context.Products.ToListAsync();
    }
}
