using Ecommerce.Application.Orders.Commands;
using Ecommerce.Domain.Repositories;
using MediatR;

namespace Ecommerce.Application.Orders.Handlers;

public class CancelOrderCommandHandler : IRequestHandler<CancelOrderCommand, bool>
{
    private readonly IOrderRepository _repository;

    public CancelOrderCommandHandler(IOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(CancelOrderCommand request, CancellationToken cancellationToken)
    {
        // 1. Procura o pedido
        var order = await _repository.GetByIdAsync(request.Id);
        if (order == null) return false;

        // 2. Executa a regra de negócio de cancelamento do Domínio
        order.Cancelar();

        // 3. Persiste a alteração na infraestrutura
        await _repository.UpdateAsync(order);

        return true;
    }
}