using Ecommerce.Domain.Entities;
using MediatR;

namespace Ecommerce.Application.Orders.Queries;

// Esta query recebe o ID por parâmetro e espera retornar um objeto Order único (ou nulo)
public record GetOrderByIdQuery(Guid Id) : IRequest<Order?>;