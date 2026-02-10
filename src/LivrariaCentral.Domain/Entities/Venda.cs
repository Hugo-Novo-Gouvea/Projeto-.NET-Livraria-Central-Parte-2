namespace LivrariaCentral.Domain.Entities;

public class Venda
{
    public int Id { get; set; }
    public int LivroId { get; set; } // Referência: Qual livro foi vendido
    // [NOVO] Propriedade de Navegação (Permite acessar venda.Livro.Titulo)
    public Livro? Livro { get; set; }
    public int Quantidade { get; set; }
    public decimal ValorTotal { get; set; }
    public DateTime DataVenda { get; set; } = DateTime.UtcNow;
}