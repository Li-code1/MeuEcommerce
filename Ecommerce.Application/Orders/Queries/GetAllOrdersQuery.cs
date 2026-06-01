using Ecommerce.Domain.Entities;
using MediatR;

namespace Ecommerce.Application.Orders.Queries;

// Esta query representa o pedido de listagem e espera receber uma coleção de Orders como resposta
public record GetAllOrdersQuery() : IRequest<IEnumerable<Order>>;