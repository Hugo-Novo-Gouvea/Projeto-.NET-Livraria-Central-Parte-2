using LivrariaCentral.Domain.Entities;

namespace LivrariaCentral.Application.Interfaces;

public interface IVendaService
{
    Task<Venda> RealizarVendaAsync(int livroId, int quantidade);
    Task<IEnumerable<Venda>> ObterHistoricoAsync();
}