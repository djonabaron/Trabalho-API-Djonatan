# Justificativas do Diagrama de Classes — Barbearia

## 1. Barbearia

**Responsabilidade:** representa o estabelecimento e organiza seus dados principais: endereço, profissionais vinculados e catálogo de serviços. Ela não deve ser fundida com Cliente ou Agendamento, pois representa o negócio que oferece os serviços.

**Atributos:** `Id` identifica o estabelecimento; `Nome` identifica comercialmente a barbearia; `Endereco` representa a localização obrigatória; `Barbeiros` reúne os profissionais vinculados; `Servicos` contém os serviços disponibilizados no catálogo.

**Métodos:** `DadosValidos()` verifica nome e endereço; `AdicionarBarbeiro()` impede duplicidade e evita vincular um profissional que já pertença a outro estabelecimento; `RemoverBarbeiro()` desvincula o profissional sem eliminar seu cadastro, respeitando a agregação; `AdicionarServico()` valida e evita duplicidade no catálogo; `PossuiBarbeiros()` e `PossuiServicos()` consultam se existem profissionais e serviços cadastrados.

## 2. Endereco

**Responsabilidade:** representa a localização física da barbearia. É uma classe separada porque possui dados próprios e uma regra de validação própria.

**Atributos:** `Id` identifica o endereço; `Rua`, `Numero`, `Bairro`, `Cidade`, `Estado` e `CEP` permitem compor a localização completa.

**Métodos:** `DadosValidos()` exige que os campos principais estejam preenchidos; `ObterEnderecoCompleto()` reúne os campos em uma representação legível.

## 3. Barbeiro

**Responsabilidade:** representa o profissional que executa os serviços. Ele existe independentemente de um agendamento e pode continuar cadastrado mesmo depois de se desligar da barbearia.

**Atributos:** `Id` identifica o profissional; `BarbeariaId` representa o vínculo opcional com um estabelecimento; `Nome` identifica o profissional; `Especialidade` registra sua área de atuação; `Ativo` indica se está ativo para a operação.

**Métodos:** `Desativar()` altera o estado ativo para inativo e recusa uma segunda desativação; `Reativar()` restaura o estado ativo e recusa uma segunda reativação.

## 4. Cliente

**Responsabilidade:** representa a pessoa que solicita os serviços e pode realizar vários agendamentos. É independente do barbeiro e do estabelecimento.

**Atributos:** `Id` identifica o cliente; `Nome` registra sua identificação; `Email` permite contato; `Telefone` permite contato telefônico.

**Método:** `DadosValidos()` exige nome, formato básico de e-mail e pelo menos dez dígitos no telefone.

## 5. Servico

**Responsabilidade:** representa uma opção oferecida no catálogo da barbearia. É separado de Agendamento porque o serviço possui preço e duração de tabela, que podem ser diferentes dos valores efetivamente registrados em uma contratação anterior.

**Atributos:** `Id` identifica o serviço; `BarbeariaId` permite registrar o vínculo com o catálogo da barbearia; `Nome` descreve o serviço; `Preco` registra o preço atual de tabela; `DuracaoMinutos` informa o tempo previsto.

**Método:** `DadosValidos()` exige nome preenchido, preço maior que zero e duração maior que zero.

## 6. Agendamento

**Responsabilidade:** representa a reserva de atendimento feita por um cliente para ser executada por um barbeiro em determinada data e hora. É uma entidade própria porque possui estado e regras de transição.

**Atributos:** `Id` identifica a reserva; `ClienteId` associa o cliente; `BarbeiroId` associa o profissional; `DataHora` registra quando ocorrerá o atendimento; `Status` representa o estado atual; `Itens` contém os serviços contratados nessa reserva.

**Métodos:** `Confirmar()` só permite a transição de `Agendado` para `Confirmado`; `Cancelar()` permite cancelar quando está `Agendado` ou `Confirmado`; `AdicionarServico()` cria um item com os dados do serviço; `CalcularTotal()` soma os preços dos itens associados.

## 7. ItemAgendamento

**Responsabilidade:** representa a participação de um serviço específico dentro de um agendamento. É necessário porque o preço e a duração contratados devem ser preservados, mesmo que os valores do catálogo sejam alterados depois.

**Atributos:** `Id` identifica o item; `AgendamentoId` identifica a reserva à qual pertence; `ServicoId` referencia o serviço do catálogo; `NomeServico` guarda o nome no momento da contratação; `PrecoCobrado` preserva o preço efetivamente contratado; `DuracaoMinutos` preserva a duração registrada.

**Métodos:** `RegistrarServico()` copia identificador, nome, preço e duração do serviço válido; `DadosValidos()` verifica se o item contém referência e valores positivos.

## Relacionamentos e multiplicidades

1. **Barbearia–Endereco — composição:** uma Barbearia possui exatamente um Endereco, e esse endereço pertence àquela barbearia. A propriedade `Endereco` é obrigatória e não nula.
2. **Barbearia–Barbeiro — agregação:** uma Barbearia pode reunir zero ou muitos Barbeiros; cada Barbeiro pode estar vinculado a zero ou uma Barbearia. O profissional pode ser desvinculado sem que seu cadastro seja apagado.
3. **Barbearia–Servico — composição:** uma Barbearia possui zero ou muitos Serviços no catálogo; um Serviço que faz parte do catálogo pertence a uma única barbearia. A coleção `Servicos` representa a propriedade do catálogo.
4. **Cliente–Agendamento — associação:** cada Agendamento referencia um Cliente; um Cliente pode possuir zero ou muitos Agendamentos.
5. **Barbeiro–Agendamento — associação:** cada Agendamento referencia um Barbeiro; um Barbeiro pode atender zero ou muitos Agendamentos.
6. **Agendamento–ItemAgendamento — composição:** um Agendamento persistido contém um ou mais ItensAgendamento; cada item pertence a um único agendamento. O serviço de aplicação exige pelo menos um item ao criar ou atualizar uma reserva.
7. **ItemAgendamento–Servico — associação da classe associativa:** cada ItemAgendamento referencia um Serviço; um Serviço pode aparecer em zero ou muitos itens de agendamento.

## Observações de implementação

- Os relacionamentos Cliente–Agendamento e Barbeiro–Agendamento são representados por identificadores (`ClienteId` e `BarbeiroId`) no modelo atual.
- O relacionamento Agendamento–Servico é resolvido por `ItemAgendamento`, e não por um `ServicoId` duplicado na classe Agendamento.
- Os repositórios são em memória; esta versão não persiste dados em banco de dados.
- `Barbearia` e `Endereco` estão implementadas como entidades de domínio, mas não possuem endpoints CRUD próprios nesta versão.
