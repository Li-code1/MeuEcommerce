# MeuEcommerce - API de Pedidos (Clean Architecture & DDD)

Este é um projeto de API robusto para gerenciamento de pedidos de e-commerce, desenvolvido em **.NET 10** aplicando as práticas mais conceituadas do mercado de tecnologia: **Clean Architecture (Arquitetura Limpa)**, **DDD (Domain-Driven Design)**, **CQRS** e **Injeção de Dependência**.

A aplicação expõe um ciclo de vida completo de pedidos documentado e testado via Swagger, utilizando validações de domínio e isolamento de infraestrutura.

---

## 🏗️ Estrutura da Arquitetura

O projeto é dividido em 4 camadas independentes, garantindo que as regras de negócio fiquem totalmente isoladas de detalhes técnicos e frameworks:

* **`Ecommerce.Domain` (Coração do Sistema):** Entidades de negócio (`Order`), validações puras e contratos de repositórios. Zero dependência de frameworks.
* **`Ecommerce.Application` (Casos de Uso):** Implementa o padrão **CQRS** dividindo as operações em *Commands* (Escrita) e *Queries* (Leitura), utilizando **MediatR** para o desacoplamento de handlers e **FluentValidation** para validação dos dados.
* **`Ecommerce.Infrastructure` (Suporte Tecnológico):** Persistência de dados com **Entity Framework Core**, repositórios concretos e infraestrutura de mensageria mapeada.
* **`Ecommerce.API` (Apresentação):** Endpoints HTTP (`Controllers`), configurações de injeção de dependência (`Program.cs`) e middleware global para tratamento de erros.

---

## 🔌 Design Modular de Infraestrutura

O projeto foi desenhado de forma flexível para permitir testes rápidos e independentes:
1. **Banco de Dados em Memória (InMemory):** Configurado para rodar imediatamente sem barreiras de infraestrutura local, mantendo toda a estrutura de mapeamento e *Migrations* pronta para o **SQL Server**.
2. **Mensageria Isolada:** O serviço para integração com filas do **RabbitMQ via Docker** encontra-se mapeado e isolado (*mockado*), permitindo a execução perfeita da API de forma 100% autônoma.

---

## 🚀 Demonstração Prática (Testes via Swagger)

Abaixo estão as evidências do funcionamento real dos endpoints da API rodando localmente:

### 1. Criação de Pedido (POST)
Payload enviado com e-mail e valor total do pedido. A API processa os dados através do comando `CreateOrderCommand`, valida as regras no Domínio e retorna o código **`201 Created`** acompanhado do identificador único (GUID) do pedido.

<p align="center">
  <img src="./images/post_1.JPG" alt="Payload do POST" width="80%">
</p>

<p align="center">
  <img src="./images/post_2.JPG" alt="Resposta 201 Created" width="80%">
</p>

---

### 2. Consulta de Pedido por ID (GET)
Utilizando o GUID gerado, a query `GetOrderByIdQuery` faz a busca direta no repositório, retornando o estado atual do pedido com o código **`200 OK`** e o status inicial `"Pending"`.

<p align="center">
  <img src="./images/post_id.JPG" alt="Busca por ID com sucesso" width="80%">
</p>

---

### 3. Atualização de Status (PUT)
O endpoint de alteração de status recebe o ID do pedido e o novo estado (ex: `"pago"`). O domínio valida se a transição é permitida e persiste a alteração, retornando o código de sucesso **`204 No Content`**.

<p align="center">
  <img src="./images/put_1.JPG" alt="Envio do PUT para alterar status" width="80%">
</p>

<p align="center">
  <img src="./images/put_2.JPG" alt="Resposta 204 do PUT" width="80%">
</p>

---

### 4. Cancelamento Lógico / Soft Delete (DELETE)
Seguindo as boas práticas de sistemas corporativos, o endpoint `DELETE` não apaga o registro fisicamente. Ele aciona o método `Cancelar()` do domínio, atualizando o status do pedido para `"Cancelado"` e preenchendo o campo `updatedAt`, garantindo a auditabilidade dos dados.

<p align="center">
  <img src="./images/delete.JPG" alt="Executando o DELETE" width="80%">
</p>

<p align="center">
  <img src="./images/cancelado.JPG" alt="Pedido consultado após o cancelamento" width="80%">
</p>

---

## 💻 Como Executar localmente

1. Certifique-se de ter o [.NET 10 SDK](https://dotnet.microsoft.com/download) instalado.
2. Abra o terminal na pasta raiz do projeto (`MeuEcommerce`) e execute:
   ```bash
   dotnet run --project Ecommerce.API/Ecommerce.API.csproj

```

3. Acesse a documentação interativa no navegador através do link:
👉 **http://localhost:5235/swagger**

```
