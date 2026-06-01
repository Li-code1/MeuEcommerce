using Ecommerce.Application.Orders.Commands;
using Ecommerce.Domain.Repositories;
using MediatR;

namespace Ecommerce.Application.Orders.Handlers;

public class UpdateOrderStatusCommandHandler : IRequestHandler<UpdateOrderStatusCommand, bool>
{
    private readonly IOrderRepository _repository;

    public UpdateOrderStatusCommandHandler(IOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(UpdateOrderStatusCommand request, CancellationToken cancellationToken)
    {
        // 1. Procura o pedido no banco
        var order = await _repository.GetByIdAsync(request.Id);
        if (order == null) return false;

        // 2. Executa a regra de negócio do Domínio
        order.StatusAtualizar(request.NovoStatus);

        // 3. Salva as alterações no banco via repositório
        await _repository.UpdateAsync(order);

        return true;
    }
}