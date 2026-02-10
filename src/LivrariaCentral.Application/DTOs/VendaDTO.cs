namespace LivrariaCentral.Application.DTOs;

public class VendaDTO
{
    public int Id { get; set; }
    public string LivroTitulo { get; set; } = string.Empty; // Já formatado com o nome!
    public int Quantidade { get; set; }
    public decimal ValorTotal { get; set; }
    public DateTime DataVenda { get; set; }
}