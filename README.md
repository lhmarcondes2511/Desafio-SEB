# Desafio SEB - Credit Card Verifier

API REST em **.NET 8** para validar e cadastrar cartões de crédito.

O validador não usa bibliotecas de terceiros para a regra de cartão: tem **Luhn** + **detecção de bandeira por prefixo/tamanho**. A aplicação usa **MediatR**, **FluentValidation**, **EF Core (SQL Server)** e expõe **Swagger**.

## Como executar

### Docker (recomendado)

API + SQL Server (RabbitMQ desabilitado):

```bash
docker compose -f docker-compose.simple.yml up --build
```

Swagger:

```text
http://localhost:5000/swagger
```

Parar:

```bash
docker compose -f docker-compose.simple.yml down
```

### Docker completo (com RabbitMQ)

```bash
docker compose up --build
```

- API/Swagger: `http://localhost:5000/swagger`
- RabbitMQ Management: `http://localhost:15672` (guest/guest)

### Local (sem Docker)

```bash
dotnet build CreditCardVerifier.sln
dotnet test CreditCardVerifier.Tests
dotnet run --project CreditCardVerifier.Api
```

Se o SQL Server não estiver acessível, a API sobe, mas o `POST /cards` retorna **503** ao tentar persistir. Ajuste a connection string em `CreditCardVerifier.Api/appsettings.json` (ou via `ConnectionStrings__SqlServer`).

## Endpoint

### `POST /cards`

```json
{
  "cardNumber": "4111111111111111",
  "fullName": "João da Silva",
  "birthDate": "1990-01-15"
}
```

Retornos:

- **201**: cadastrado (retorna `id`, `brand`, `createdAt`)
- **400**: payload inválido ou cartão inválido
- **503**: banco indisponível/configuração incorreta

## Regras de validação

| Bandeira   | Prefixo      | Tamanho |
|------------|--------------|---------|
| AMEX       | 34, 37       | 15      |
| Discover   | 6011         | 16      |
| MasterCard | 51-55        | 16      |
| Visa       | 4            | 13 ou 16|

Luhn:

- percorre da direita para a esquerda, dobrando dígitos alternados
- se o dobro passar de 9, subtrai 9
- válido quando `sum % 10 == 0`

## RabbitMQ (opcional)

Por padrão, `RabbitMQ:Enabled=false`. No compose completo ele é habilitado via variável de ambiente.

Para verificar consumo/publicação:

```bash
docker compose logs -f api
```

## Testes

```bash
dotnet test CreditCardVerifier.Tests
```
