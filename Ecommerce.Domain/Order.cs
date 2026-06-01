namespace Ecommerce.Domain.Entities;

public class Order
{
    // Propriedades da Entidade
    public Guid Id { get; private set; }
    public string CustomerEmail { get; private set; } = string.Empty;
    public decimal TotalAmount { get; private set; }
    public string Status { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    // Construtor usado pelo Entity Framework
    private Order() { }

    // Construtor principal usado na criação do pedido
    public Order(string customerEmail, decimal totalAmount)
    {
        if (string.IsNullOrWhiteSpace(customerEmail))
            throw new ArgumentException("O e-mail do cliente é obrigatório.");

        if (totalAmount <= 0)
            throw new ArgumentException("O valor total do pedido deve ser maior que zero.");

        Id = Guid.NewGuid();
        CustomerEmail = customerEmail;
        TotalAmount = totalAmount;
        Status = "Pending"; // Todo pedido nasce pendente
        CreatedAt = DateTime.UtcNow;
    }

    // Método de Domínio para Atualizar o Status 
    public void StatusAtualizar(string novoStatus)
    {
        if (Status == "Cancelado")
        {
            throw new InvalidOperationException("Não é possível alterar o status de um pedido cancelado.");
        }

        Status = novoStatus;
        UpdatedAt = DateTime.UtcNow;
    }
    public void Cancelar()
{
    if (Status == "Cancelado")
    {
        throw new InvalidOperationException("Este pedido já se encontra cancelado.");
    }

    Status = "Cancelado";
    UpdatedAt = DateTime.UtcNow;
}
}