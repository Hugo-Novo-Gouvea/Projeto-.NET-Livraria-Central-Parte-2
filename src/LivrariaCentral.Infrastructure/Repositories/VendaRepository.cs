using LivrariaCentral.Domain.Entities;
using LivrariaCentral.Domain.Interfaces;
using LivrariaCentral.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LivrariaCentral.Infrastructure.Repositories;

public class VendaRepository : IVendaRepository
{
    private readonly AppDbContext _context;

    public VendaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AdicionarAsync(Venda venda)
    {
        _context.Vendas.Add(venda);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Venda>> ObterTodasComLivrosAsync()
    {
    // O "Include" faz o JOIN automático com a tabela de Livros
    return await _context.Vendas
        .Include(v => v.Livro) 
        .OrderByDescending(v => v.DataVenda)
        .ToListAsync();
    }
}