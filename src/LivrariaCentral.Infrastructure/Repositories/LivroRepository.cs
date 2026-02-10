using LivrariaCentral.Domain.Entities;
using LivrariaCentral.Domain.Interfaces;
using LivrariaCentral.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LivrariaCentral.Infrastructure.Repositories;

public class LivroRepository : ILivroRepository
{
    private readonly AppDbContext _context;

    public LivroRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Livro>> ObterTodosAsync()
    {
        return await _context.Livros.ToListAsync();
    }

    public async Task<Livro?> ObterPorIdAsync(int id)
    {
        return await _context.Livros.FindAsync(id);
    }

    public async Task<Livro> AdicionarAsync(Livro livro)
    {
        _context.Livros.Add(livro);
        await _context.SaveChangesAsync();
        return livro;
    }

    public async Task AtualizarAsync(Livro livro)
    {
        _context.Entry(livro).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task RemoverAsync(int id)
    {
        var livro = await _context.Livros.FindAsync(id);
        if (livro != null)
        {
            _context.Livros.Remove(livro);
            await _context.SaveChangesAsync();
        }
    }
}