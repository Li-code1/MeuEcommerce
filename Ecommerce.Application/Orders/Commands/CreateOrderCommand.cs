using MediatR;

namespace Ecommerce.Application.Orders.Commands;

/// <summary>
/// Comando CQRS que representa a intenção de criar um novo pedido.
/// </summary>
public record CreateOrderCommand(string CustomerEmail, decimal TotalAmount) : IRequest<Guid>;