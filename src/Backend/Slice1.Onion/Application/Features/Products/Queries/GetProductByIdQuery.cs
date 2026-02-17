using DotnetVS.SharedKernel.Abstractions;
using Slice1.Onion.Domain;

namespace Slice1.Onion.Application.Features.Products.Queries;

public record GetProductByIdQuery(int Id) : IQuery<Product?>;
