using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using LivrariaCentral.Domain.Entities;
using LivrariaCentral.Application.Interfaces; // <--- Usa o Service agora
using AutoMapper;
using LivrariaCentral.Application.DTOs;

namespace LivrariaCentral.API.Controllers;

[ApiController]
[Route("api/vendas")]
[Authorize]
public class VendasController : ControllerBase
{
    private readonly IVendaService _vendaService;
    private readonly IMapper _mapper;
    private readonly ILogger<VendasController> _logger;

    public VendasController(IVendaService vendaService, IMapper mapper, ILogger<VendasController> logger)
    {
        _vendaService = vendaService;
        _mapper = mapper;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> RealizarVenda(VendaCreateDTO vendaDto)
    {
        // Olha como ficou limpo! Sem try-catch.
        // Se der erro de validação (FluentValidation), nem chega aqui.
        // Se der erro de regra (Estoque), o Service joga a exceção e o Middleware trata.
        
        var vendaRealizada = await _vendaService.RealizarVendaAsync(vendaDto.LivroId, vendaDto.Quantidade);

        _logger.LogInformation("Venda realizada com sucesso: ID {Id}", vendaRealizada.Id);

        return Ok(new { mensagem = "Venda realizada com sucesso!" });
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<VendaDTO>>> GetVendas()
    {
        // 1. Busca dados do Service (que busca do Repo com Join)
        var vendas = await _vendaService.ObterHistoricoAsync();
        
        // 2. O AutoMapper converte e preenche "LivroTitulo" automaticamente!
        var vendasDto = _mapper.Map<IEnumerable<VendaDTO>>(vendas);
        
        return Ok(vendasDto);
    }

    // O endpoint GetVendas (Histórico) continua quebrado/temporário por enquanto.
    // Vamos corrigi-lo na próxima sessão quando falarmos de DTOs.
    // Se quiser, pode comentar o método GetVendas abaixo se ele estiver dando erro, 
    // ou manter como está apenas para compilar.
}