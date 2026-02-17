using DotnetVS.SharedKernel.Abstractions;
using Slice1.Onion.Domain;

namespace Slice1.Onion.Application.Features.Products.Commands;

public record CreateProductCommand(string Name, decimal Price) : ICommand<Product>;
