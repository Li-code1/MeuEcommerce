using Ecommerce.API.Middleware;
using Ecommerce.Application.Orders.Handlers;
using Ecommerce.Domain.Repositories;
using Ecommerce.Infrastructure.Persistence;
using Ecommerce.Infrastructure.Repositories;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Configurar Banco de Dados SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("EcommerceDb"));

// 2. Registrar Repositórios (Injeção de Dependência)
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

// 3. Registrar MediatR e FluentValidation automatizados
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateOrderCommandHandler).Assembly));
builder.Services.AddValidatorsFromAssembly(typeof(CreateOrderCommandHandler).Assembly);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Configuração do Swagger (Agora com o pacote instalado vai funcionar!)
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Middleware de tratamento de erros global
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();