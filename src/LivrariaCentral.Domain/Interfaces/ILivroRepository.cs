using LivrariaCentral.Domain.Entities;

namespace LivrariaCentral.Domain.Interfaces;

public interface ILivroRepository
{
    Task<IEnumerable<Livro>> ObterTodosAsync();
    Task<Livro?> ObterPorIdAsync(int id);
    Task<Livro> AdicionarAsync(Livro livro);
    Task AtualizarAsync(Livro livro);
    Task RemoverAsync(int id);
}