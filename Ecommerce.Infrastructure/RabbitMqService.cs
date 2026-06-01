using System.Text;
using System.Text.Json;
using RabbitMQ.Client;

namespace Ecommerce.Infrastructure.Messaging;

public class RabbitMqService
{
    public void Publish(string queueName, object message)
    {
        // Método vazio temporário para o build passar sem precisar do Docker/RabbitMQ ativo agora
    }
}