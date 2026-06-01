using MediatR;

namespace Ecommerce.Application.Orders.Commands;

// O comando precisa apenas do ID do pedido que será cancelado
public record CancelOrderCommand(Guid Id) : IRequest<bool>;