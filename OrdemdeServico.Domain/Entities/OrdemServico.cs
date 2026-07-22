using OrdemdeServico.Domain.Exceptions;
using OrdemdeServico.Domain.ValueObjects;

namespace OrdemdeServico.Domain.Entities;

public class OrdemServico
{
    public Guid Id { get; private set; }
    public string? Titulo { get; private set; }
    public string? Descricao { get; private set; }
    public string? Cliente { get; private set; }
    public StatusOS Status { get; private set; }
    public PrioridadeOS Prioridade { get; private set; }
    public DateTime DataCriacao { get; private set; }
    public DateTime DataAtualizacao { get; private set; }

    public OrdemServico(string titulo, string descricao, string cliente, PrioridadeOS prioridade)
    {
        Id = Guid.NewGuid();
        Titulo = titulo;
        Descricao = descricao;
        Cliente = cliente;
        Status = StatusOS.Aberta;
        DataCriacao = DateTime.UtcNow;
        DataAtualizacao = DateTime.UtcNow;
        Prioridade = prioridade;
    }

    public void AtualizarOS(string titulo, string descricao, string cliente, StatusOS status, PrioridadeOS prioridade)
    {
        Titulo = titulo;
        Descricao = descricao;
        Cliente = cliente;
        Status = status;
        Prioridade = prioridade;
        DataAtualizacao = DateTime.UtcNow;
    }
    // A Máquina de Estados: Regras claras de transição
    public void AlterarStatus(StatusOS novoStatus)
    {
        // Exemplo de regra: Uma OS cancelada não pode mudar de status
        if (Status == StatusOS.Cancelada)
            throw new RegraNegocioException("Ordens de serviço canceladas não podem ter seu status alterado.");

        // Exemplo de regra: Não pode pular direto de Aberta para Concluída sem passar por EmAndamento (opcional, mas demonstra domínio)
        if (Status == StatusOS.Aberta && novoStatus == StatusOS.Concluida)
            throw new RegraNegocioException("Uma ordem aberta precisa ir para 'Em Andamento' antes de ser concluída.");

        Status = novoStatus;
        DataAtualizacao = DateTime.UtcNow;
    }

    public void CriarOS(string titulo, string descricao, string cliente, PrioridadeOS prioridade)
    {
        Id = Guid.NewGuid();
        Titulo = titulo;
        Descricao = descricao;
        Cliente = cliente;
        Status = StatusOS.Aberta;
        DataCriacao = DateTime.UtcNow;
        DataAtualizacao = DataCriacao;
        Prioridade = prioridade;
    }

}
