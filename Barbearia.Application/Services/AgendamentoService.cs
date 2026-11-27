using Barbearia.Application.Interfaces;
using Barbearia.Domain.Entities;

namespace Barbearia.Application.Services;

public class AgendamentoService
{
    private readonly IAgendamentoRepository _repository;
    private readonly IClienteRepository _clienteRepository;
    private readonly IBarbeiroRepository _barbeiroRepository;
    private readonly IServicoRepository _servicoRepository;

    public AgendamentoService(
        IAgendamentoRepository repository,
        IClienteRepository clienteRepository,
        IBarbeiroRepository barbeiroRepository,
        IServicoRepository servicoRepository)
    {
        _repository = repository;
        _clienteRepository = clienteRepository;
        _barbeiroRepository = barbeiroRepository;
        _servicoRepository = servicoRepository;
    }

    public List<Agendamento> ObterTodos()
    {
        return _repository.ObterTodos();
    }

    public Agendamento? ObterPorId(int id)
    {
        return _repository.ObterPorId(id);
    }

    public bool Adicionar(Agendamento agendamento)
    {
        if (!ReferenciasValidas(agendamento) || !PrepararNovosItens(agendamento))
            return false;

        _repository.Adicionar(agendamento);
        return true;
    }

    public bool Atualizar(Agendamento agendamento)
    {
        var existente = _repository.ObterPorId(agendamento.Id);

        if (existente == null || !ReferenciasValidas(agendamento)
            || agendamento.Itens == null || agendamento.Itens.Count == 0)
            return false;

        // O status só pode mudar pelos métodos Confirmar() e Cancelar().
        agendamento.Status = existente.Status;

        foreach (var item in agendamento.Itens)
        {
            if (item.Id > 0)
            {
                var itemExistente = existente.Itens.FirstOrDefault(i => i.Id == item.Id);

                if (itemExistente == null || itemExistente.ServicoId != item.ServicoId)
                    return false;

                // Mantém os dados e o preço contratados originalmente.
                item.NomeServico = itemExistente.NomeServico;
                item.PrecoCobrado = itemExistente.PrecoCobrado;
                item.DuracaoMinutos = itemExistente.DuracaoMinutos;
            }
            else
            {
                var servico = _servicoRepository.ObterPorId(item.ServicoId);

                if (servico == null || !item.RegistrarServico(servico))
                    return false;
            }
        }

        return _repository.Atualizar(agendamento);
    }

    public bool Remover(int id)
    {
        return _repository.Remover(id);
    }

    public bool Confirmar(int id)
    {
        var agendamento = _repository.ObterPorId(id);

        if (agendamento == null || !agendamento.Confirmar())
            return false;

        return _repository.Atualizar(agendamento);
    }

    public bool Cancelar(int id)
    {
        var agendamento = _repository.ObterPorId(id);

        if (agendamento == null || !agendamento.Cancelar())
            return false;

        return _repository.Atualizar(agendamento);
    }

    private bool ReferenciasValidas(Agendamento agendamento)
    {
        if (agendamento == null)
            return false;

        var cliente = _clienteRepository.ObterPorId(agendamento.ClienteId);
        var barbeiro = _barbeiroRepository.ObterPorId(agendamento.BarbeiroId);

        return cliente != null && barbeiro != null && barbeiro.Ativo;
    }

    private bool PrepararNovosItens(Agendamento agendamento)
    {
        if (agendamento.Itens == null || agendamento.Itens.Count == 0)
            return false;

        foreach (var item in agendamento.Itens)
        {
            var servico = _servicoRepository.ObterPorId(item.ServicoId);

            if (servico == null || !item.RegistrarServico(servico))
                return false;

            // Os identificadores do item são controlados pelo repositório.
            item.Id = 0;
            item.AgendamentoId = 0;
        }

        return true;
    }
}
