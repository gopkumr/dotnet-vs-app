using DotnetVS.SharedKernel.Abstractions;
using Microsoft.EntityFrameworkCore;
using Slice1.Onion.Domain;
using Slice1.Onion.Infrastructure;

namespace Slice1.Onion.Application.Features.Products.Queries;

public class GetProductByIdHandler : IQueryHandler<GetProductByIdQuery, Product?>
{
    private readonly Slice1DbContext _context;

    public GetProductByIdHandler(Slice1DbContext context)
    {
        _context = context;
    }

    public async Task<Product?> Handle(GetProductByIdQuery query, CancellationToken cancellationToken = default)
    {
        return await _context.Products.FindAsync(new object[] { query.Id }, cancellationToken: cancellationToken);
    }
}
