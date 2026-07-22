using OrdemdeServico.Domain.Entities;

namespace OrdemdeServico.Domain.Interfaces;

public interface IOrdemServicoRepository
{
    Task<OrdemServico> ObterPorIdAsync(Guid id);
    Task<IEnumerable<OrdemServico>> ObterTodosAsync();
    Task AdicionarAsync(OrdemServico ordemServico);
    Task AtualizarAsync(OrdemServico ordemServico);
    Task RemoverAsync(Guid id);
}
