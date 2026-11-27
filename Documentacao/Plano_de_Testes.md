# Plano de Testes — Barbearia API

Execute a API com `dotnet run --project Barbearia.Api` e abra `http://localhost:5201/swagger`.

> Os dados ficam em memória. Faça os cadastros nesta ordem na mesma execução da aplicação. Ao reiniciar, será necessário cadastrar tudo novamente.

## 1. Cadastrar cliente

`POST /clientes`

```json
{
  "nome": "João Silva",
  "email": "joao@email.com",
  "telefone": "49999999999"
}
```

Esperado: `201 Created`. Anote o ID.

Teste negativo: enviar nome vazio ou e-mail inválido. Esperado: `400 Bad Request`.

## 2. Cadastrar barbeiro

`POST /barbeiros`

```json
{
  "nome": "Carlos",
  "especialidade": "Corte masculino",
  "ativo": true
}
```

Esperado: `201 Created`. Anote o ID.

## 3. Testar estado do barbeiro

- `PUT /barbeiros/{id}/desativar`: esperado `200 OK` na primeira chamada.
- Repetir desativação: esperado `400 Bad Request`.
- `PUT /barbeiros/{id}/reativar`: esperado `200 OK`.
- Repetir reativação: esperado `400 Bad Request`.

## 4. Cadastrar serviço

`POST /servicos`

```json
{
  "nome": "Corte masculino",
  "preco": 45.00,
  "duracaoMinutos": 40
}
```

Esperado: `201 Created`. Anote o ID.

Teste negativo: preço zero ou duração zero. Esperado: `400 Bad Request`.

## 5. Criar agendamento com item

`POST /agendamentos`

```json
{
  "clienteId": 1,
  "barbeiroId": 1,
  "dataHora": "2026-11-28T14:00:00",
  "status": "Agendado",
  "itens": [
    {
      "servicoId": 1
    }
  ]
}
```

Use os IDs efetivamente retornados nos cadastros anteriores. Esperado: `201 Created`. A resposta deverá conter `NomeServico`, `PrecoCobrado` e `DuracaoMinutos` preenchidos a partir do catálogo.

Teste negativo: usar um `ServicoId` inexistente ou enviar `itens` vazio. Esperado: `400 Bad Request`.

## 6. Testar regras do agendamento

- `PUT /agendamentos/{id}/confirmar`: `200 OK` quando o status é `Agendado`.
- Confirmar novamente: `400 Bad Request`.
- `PUT /agendamentos/{id}/cancelar`: `200 OK` quando o status é `Agendado` ou `Confirmado`.
- Confirmar depois de cancelar: `400 Bad Request`.

## 7. Conferir consultas e total

- `GET /clientes`, `GET /barbeiros`, `GET /servicos`, `GET /agendamentos`.
- Conferir em `GET /agendamentos/{id}` se os itens e seus preços estão registrados.
- `CalcularTotal()` soma o campo `PrecoCobrado` de cada item.

## Limitações conhecidas

A disponibilidade por conflito de horário ainda não é verificada. Os repositórios são em memória, portanto os dados são perdidos ao encerrar ou reiniciar a aplicação. Não apresente essas funcionalidades como persistência ou controle de agenda concorrente.
