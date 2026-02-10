namespace LivrariaCentral.Application.DTOs;

public class LivroCreateDTO
{
    public string Titulo { get; set; } = string.Empty;
    public string Autor { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public int Estoque { get; set; }
}