using Microsoft.AspNetCore.Mvc;
using LivrariaCentral.Domain.Entities;
using LivrariaCentral.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using AutoMapper; // <--- Novo
using LivrariaCentral.Application.DTOs; // <--- Novo

namespace LivrariaCentral.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class LivrosController : ControllerBase
{
    private readonly ILivroRepository _repository;
    private readonly IMapper _mapper; // <--- Novo
    private readonly ILogger<LivrosController> _logger;

    public LivrosController(ILivroRepository repository, IMapper mapper, ILogger<LivrosController> logger)
    {
        _repository = repository;
        _mapper = mapper;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<LivroDTO>>> GetLivros()
    {
        var livros = await _repository.ObterTodosAsync();
        // Converte a lista de Entidades para lista de DTOs
        var livrosDto = _mapper.Map<IEnumerable<LivroDTO>>(livros);
        return Ok(livrosDto);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<LivroDTO>> GetLivro(int id)
    {
        var livro = await _repository.ObterPorIdAsync(id);
        if (livro == null) return NotFound();
        
        // Converte Entidade -> DTO
        var livroDto = _mapper.Map<LivroDTO>(livro);
        return Ok(livroDto);
    }

    [HttpPost]
    public async Task<ActionResult<LivroDTO>> PostLivro(LivroCreateDTO livroDto)
    {
        // Converte DTO de Entrada -> Entidade
        var livro = _mapper.Map<Livro>(livroDto);
        
        await _repository.AdicionarAsync(livro);
        _logger.LogInformation("Livro cadastrado: {Titulo}", livro.Titulo);
        
        // Converte Entidade Salva -> DTO de Saída
        var livroRetorno = _mapper.Map<LivroDTO>(livro);
        
        return CreatedAtAction(nameof(GetLivro), new { id = livro.Id }, livroRetorno);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutLivro(int id, LivroDTO livroDto)
    {
        if (id != livroDto.Id) return BadRequest();
        
        // Mapeia as alterações para a entidade (idealmente buscaria do banco antes, mas simplificaremos)
        var livro = _mapper.Map<Livro>(livroDto);
        
        await _repository.AtualizarAsync(livro);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteLivro(int id)
    {
        await _repository.RemoverAsync(id);
        return NoContent();
    }
}