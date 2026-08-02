# PayFlow

Backend desenvolvido em **.NET** para simular uma carteira digital, permitindo transferências financeiras entre usuários de forma segura e transacional.

> **Projeto desenvolvido para estudo e prática de arquitetura backend, utilizando como referência um desafio técnico público do PicPay. Toda a implementação, arquitetura e decisões técnicas foram desenvolvidas de forma independente.**

---

## Sobre o projeto

O objetivo do PayFlow é simular uma plataforma simplificada de pagamentos digitais, onde usuários possuem carteiras com saldo e podem realizar transferências entre si.

Além da implementação das regras de negócio propostas pelo desafio, o projeto busca demonstrar boas práticas de desenvolvimento backend, organização em camadas, princípios de arquitetura limpa e código de fácil manutenção.

---

## Objetivo do desafio

O desafio consiste em implementar um serviço REST responsável por realizar transferências entre usuários, respeitando regras de negócio comuns em sistemas financeiros.

Cada transferência deve garantir a consistência dos dados, validar regras antes da movimentação financeira e integrar-se com serviços externos responsáveis pela autorização da transação e envio de notificações.

---

## Regras de negócio

As seguintes regras fazem parte da especificação do desafio:

- Cadastro de usuários comuns e lojistas;
- Cada usuário possui:
  - Nome completo
  - CPF/CNPJ
  - E-mail
  - Senha
- CPF/CNPJ e e-mail devem ser únicos;
- Usuários comuns podem enviar dinheiro;
- Lojistas apenas recebem transferências;
- O pagador deve possuir saldo suficiente;
- Antes da transferência deve ser consultado um serviço autorizador externo;
- A transferência deve ocorrer dentro de uma transação, garantindo rollback em caso de falha;
- Após a transferência deve ser enviada uma notificação ao recebedor através de um serviço externo;
- O serviço deve disponibilizar uma API REST.

---

## Fluxo da transferência

O fluxo implementado segue a seguinte sequência:

1. Receber a requisição de transferência;
2. Validar os dados enviados;
3. Verificar se pagador e recebedor existem;
4. Validar se o pagador é um usuário comum;
5. Verificar saldo disponível;
6. Consultar o serviço autorizador externo;
7. Debitar o saldo do pagador;
8. Creditar o saldo do recebedor;
9. Persistir a transação;
10. Enviar notificação ao recebedor.

Caso qualquer etapa falhe, a operação deve ser cancelada e nenhuma alteração deve permanecer persistida.

---

## Endpoint principal

```http
POST /transfer

Content-Type: application/json

{
    "value": 100.00,
    "payer": 4,
    "payee": 15
}
```

---

## Arquitetura

O projeto foi desenvolvido seguindo os princípios de **Clean Architecture**, separando responsabilidades entre domínio, aplicação, infraestrutura e API.

```
src/
│
├── PayFlow.Api
├── PayFlow.Application
├── PayFlow.Domain
├── PayFlow.Infrastructure
└── PayFlow.Shared
```

Cada camada possui responsabilidades bem definidas:

| Camada | Responsabilidade |
|---------|------------------|
| Domain | Entidades, regras de negócio e contratos |
| Application | Casos de uso e orquestração |
| Infrastructure | Persistência, serviços externos e integrações |
| Api | Endpoints HTTP e configuração da aplicação |

---

##️ Tecnologias

- .NET
- ASP.NET Core
- Entity Framework Core
- MySQL
- Docker
- Swagger / OpenAPI
- FluentValidation

---

## Executando o projeto

Clone o repositório:

```bash
git clone https://github.com/seuusuario/payflow.git
```

Suba a infraestrutura:

```bash
docker compose up -d
```

Execute as migrations:

```bash
dotnet ef database update
```

Inicie a aplicação:

```bash
dotnet run
```

A documentação da API estará disponível em:

```
http://localhost:5000/swagger
```

---

## Serviços externos utilizados

Durante a transferência são utilizados os seguintes serviços mock fornecidos pelo desafio:

### Autorização

```
GET https://util.devi.tools/api/v2/authorize
```

Responsável por autorizar ou negar uma transferência.

### Notificação

```
POST https://util.devi.tools/api/v1/notify
```

Responsável por simular o envio de uma notificação ao recebedor.

---

## Próximas melhorias

- Testes unitários
- Testes de integração
- Idempotência das transferências
- Controle de concorrência
- Logs estruturados
- Outbox Pattern
- Mensageria
- Observabilidade
- Autenticação JWT

---

## Licença

Projeto desenvolvido exclusivamente para fins de estudo e demonstração de conhecimentos em desenvolvimento backend.