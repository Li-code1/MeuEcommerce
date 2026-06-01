using Ecommerce.Application.Orders.Commands;
using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Repositories;
using MediatR;

namespace Ecommerce.Application.Orders.Handlers;

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Guid>
{
    private readonly IOrderRepository _repository;

    public CreateOrderCommandHandler(IOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        // 1. Instancia a entidade de domínio aplicando as regras de negócio do DDD
        var order = new Order(request.CustomerEmail, request.TotalAmount);

        // 2. Persiste o pedido na base de dados via repositório
        await _repository.AddAsync(order);

        // 3. RabbitMQ comentado temporariamente para evitar conflitos com o Docker
        // _messageBus.Publish("order-created-queue", orderCreatedEvent);

        return order.Id;
    }
}