using MediatR;

namespace Ecommerce.Application.Orders.Commands;

// O comando recebe o ID do pedido que queremos alterar e o novo status
public record UpdateOrderStatusCommand(Guid Id, string NovoStatus) : IRequest<bool>;