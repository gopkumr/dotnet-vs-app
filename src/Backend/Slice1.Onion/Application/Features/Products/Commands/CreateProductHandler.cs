using DotnetVS.SharedKernel.Abstractions;
using Microsoft.EntityFrameworkCore;
using Slice1.Onion.Domain;
using Slice1.Onion.Infrastructure;

namespace Slice1.Onion.Application.Features.Products.Commands;

public class CreateProductHandler : ICommandHandler<CreateProductCommand, Product>
{
    private readonly Slice1DbContext _context;

    public CreateProductHandler(Slice1DbContext context)
    {
        _context = context;
    }

    public async Task<Product> Handle(CreateProductCommand command, CancellationToken cancellationToken = default)
    {
        var product = new Product
        {
            Name = command.Name,
            Price = command.Price
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync(cancellationToken);
        return product;
    }
}
