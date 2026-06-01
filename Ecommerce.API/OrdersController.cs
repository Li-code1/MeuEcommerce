using Ecommerce.Application.Orders.Commands;
using Ecommerce.Application.Orders.Queries; // <-- IMPORTANTE ADICIONAR
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrdersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderCommand command)
    {
        var orderId = await _mediator.Send(command);
        return CreatedAtAction(nameof(CreateOrder), new { id = orderId }, new { Id = orderId });
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllOrders()
    {
        var query = new GetAllOrdersQuery();
        var orders = await _mediator.Send(query);
        return Ok(orders);
    }
    [HttpGet("{id:guid}")]
[ProducesResponseType(StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
public async Task<IActionResult> GetOrderById([FromRoute] Guid id)
{
    var query = new GetOrderByIdQuery(id);
    var order = await _mediator.Send(query);

    if (order == null)
    {
        return NotFound(new { Mensagem = $"Pedido com o ID {id} não foi encontrado." });
    }

    return Ok(order);
}
[HttpPut("{id:guid}/status")]
[ProducesResponseType(StatusCodes.Status204NoContent)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
public async Task<IActionResult> UpdateStatus([FromRoute] Guid id, [FromBody] string novoStatus)
{
    var command = new UpdateOrderStatusCommand(id, novoStatus);
    var atualizado = await _mediator.Send(command);

    if (!atualizado)
    {
        return NotFound(new { Mensagem = $"Pedido com o ID {id} não foi encontrado para atualização." });
    }

    return NoContent(); // Código 204 significa sucesso, mas sem conteúdo de retorno
}
[HttpDelete("{id:guid}")]
[ProducesResponseType(StatusCodes.Status204NoContent)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
public async Task<IActionResult> CancelOrder([FromRoute] Guid id)
{
    var command = new CancelOrderCommand(id);
    var cancelado = await _mediator.Send(command);

    if (!cancelado)
    {
        return NotFound(new { Mensagem = $"Pedido com o ID {id} não foi encontrado para cancelamento." });
    }

    return NoContent(); // Retorna 204 Sucesso sem conteúdo
}
}