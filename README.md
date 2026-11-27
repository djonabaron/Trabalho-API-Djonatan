# Barbearia API

API REST para gerenciamento de uma barbearia, desenvolvida em C# com ASP.NET Core Minimal APIs e arquitetura em quatro camadas.

## Tecnologias

- .NET 10
- C#
- ASP.NET Core Minimal APIs
- Swagger / OpenAPI (Swashbuckle)
- Armazenamento em memória (`List<T>`)

## Estrutura

- `Barbearia.Domain`: entidades e regras de domínio.
- `Barbearia.Application`: interfaces de repositório e serviços de aplicação.
- `Barbearia.Infrastructure`: repositórios em memória.
- `Barbearia.Api`: endpoints HTTP, Swagger e injeção de dependências.

## Executar

Abra um terminal nesta pasta (`Barbearia`) e execute:

```powershell
dotnet restore Barbearia.slnx
dotnet build Barbearia.slnx
dotnet run --project Barbearia.Api
```

Swagger: <http://localhost:5201/swagger>

É necessário ter o SDK do .NET 10 instalado.

## Recursos da API

- Clientes: operações GET, POST, PUT e DELETE.
- Barbeiros: operações CRUD, desativação e reativação.
- Serviços: operações CRUD com validação de nome, preço e duração.
- Agendamentos: operações CRUD, confirmação, cancelamento e itens de serviço.

## Regras de domínio demonstradas

- Cliente valida nome, formato básico de e-mail e telefone.
- Barbeiro permite desativação e reativação, evitando repetir a mesma transição.
- Serviço exige nome, preço positivo e duração positiva.
- Agendamento só pode ser confirmado quando está `Agendado` e só pode ser cancelado quando está `Agendado` ou `Confirmado`.
- A criação de agendamento verifica se o cliente existe, se o barbeiro existe e está ativo, e se cada serviço do item existe no catálogo.
- Um agendamento persistido deve conter pelo menos um `ItemAgendamento`.
- `ItemAgendamento` consulta o serviço no catálogo e guarda uma cópia do nome, preço e duração do serviço no momento da contratação.
- Barbearia valida seu nome/endereço, impede barbeiros e serviços duplicados no respectivo conjunto e permite desvincular um barbeiro sem excluir o cadastro do profissional.

## Limitações conhecidas

- Os repositórios usam listas em memória. Os dados são apagados quando a aplicação é encerrada ou reiniciada. Não há banco de dados nesta versão.
- `Barbearia` e `Endereco` fazem parte do modelo de domínio e do UML, mas não possuem endpoints CRUD próprios nesta versão. Os endpoints operacionais disponíveis são os de Cliente, Barbeiro, Serviço e Agendamento.
- O controle de conflito/indisponibilidade de horários não foi implementado.

## Documentação do trabalho

- `Diagrama_UML_Barbearia_Final.drawio`: diagrama de classes editável.
- `Documentacao/Justificativas_UML.md`: justificativas de classes, atributos, métodos e relacionamentos.
- `Documentacao/Plano_de_Testes.md`: sequência sugerida de testes no Swagger.
