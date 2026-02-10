using LivrariaCentral.Domain.Entities;

namespace LivrariaCentral.Domain.Interfaces;

public interface IVendaRepository
{
    Task AdicionarAsync(Venda venda);
    Task<IEnumerable<Venda>> ObterTodasComLivrosAsync();
}