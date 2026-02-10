namespace LivrariaCentral.Application.DTOs;

public class LivroDTO
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Autor { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public int Estoque { get; set; }
    // Note que não devolvemos DataCadastro aqui, escondendo dados internos!
}