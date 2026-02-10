using LivrariaCentral.Application.Interfaces;
using LivrariaCentral.Domain.Entities;
using LivrariaCentral.Domain.Interfaces;
using LivrariaCentral.Domain.Exceptions;

namespace LivrariaCentral.Application.Services;

public class VendaService : IVendaService
{
    private readonly ILivroRepository _livroRepository;
    private readonly IVendaRepository _vendaRepository;

    public VendaService(ILivroRepository livroRepository, IVendaRepository vendaRepository)
    {
        _livroRepository = livroRepository;
        _vendaRepository = vendaRepository;
    }

    public async Task<Venda> RealizarVendaAsync(int livroId, int quantidade)
    {
        // 1. Busca o livro (Usando Repositório de Livros)
        var livro = await _livroRepository.ObterPorIdAsync(livroId);
        
        if (livro == null) 
            throw new RegraNegocioException("Livro não encontrado.");

        // 2. Valida Estoque
        if (livro.Estoque < quantidade)
            throw new RegraNegocioException($"Estoque insuficiente. Restam apenas {livro.Estoque}.");

        // 3. Cria a Venda e Calcula (Regra de Negócio)
        var venda = new Venda
        {
            LivroId = livroId,
            Quantidade = quantidade,
            ValorTotal = livro.Preco * quantidade,
            DataVenda = DateTime.UtcNow
        };

        // 4. Salva a Venda (Usando Repositório de Vendas)
        await _vendaRepository.AdicionarAsync(venda);

        // 5. Atualiza o Estoque (Usando Repositório de Livros)
        livro.Estoque -= quantidade;
        await _livroRepository.AtualizarAsync(livro);

        return venda;
    }

    public async Task<IEnumerable<Venda>> ObterHistoricoAsync() => await _vendaRepository.ObterTodasComLivrosAsync();
}