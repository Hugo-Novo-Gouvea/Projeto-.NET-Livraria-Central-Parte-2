using LivrariaCentral.Application.Services;
using LivrariaCentral.Domain.Entities;
using LivrariaCentral.Domain.Exceptions;
using LivrariaCentral.Domain.Interfaces;
using Moq;
using Xunit;

namespace LivrariaCentral.Tests.Services;

public class VendaServiceTests
{
    // Mocks (Objetos Falsos)
    private readonly Mock<ILivroRepository> _livroRepoMock;
    private readonly Mock<IVendaRepository> _vendaRepoMock;
    
    // O Service Real que vamos testar
    private readonly VendaService _service;

    public VendaServiceTests()
    {
        // Inicializa os Mocks
        _livroRepoMock = new Mock<ILivroRepository>();
        _vendaRepoMock = new Mock<IVendaRepository>();

        // Injeta os Mocks no Service
        _service = new VendaService(_livroRepoMock.Object, _vendaRepoMock.Object);
    }

    [Fact] // Indica que é um teste
    public async Task RealizarVenda_LivroInexistente_DeveLancarException()
    {
        // ARRANGE (Preparação)
        // Configura o Mock para retornar NULL quando buscar qualquer ID
        _livroRepoMock.Setup(repo => repo.ObterPorIdAsync(It.IsAny<int>()))
            .ReturnsAsync((Livro?)null);

        // ACT & ASSERT (Ação e Verificação)
        // Espera que o serviço lance RegraNegocioException com a mensagem correta
        var exception = await Assert.ThrowsAsync<RegraNegocioException>(() => 
            _service.RealizarVendaAsync(1, 1));

        Assert.Equal("Livro não encontrado.", exception.Message);
    }

    [Fact]
    public async Task RealizarVenda_EstoqueInsuficiente_DeveLancarException()
    {
        // ARRANGE
        var livroComPoucoEstoque = new Livro { Id = 1, Titulo = "Teste", Estoque = 5 };
        
        _livroRepoMock.Setup(repo => repo.ObterPorIdAsync(1))
            .ReturnsAsync(livroComPoucoEstoque);

        // ACT & ASSERT
        // Tenta comprar 10 (tem 5)
        var exception = await Assert.ThrowsAsync<RegraNegocioException>(() => 
            _service.RealizarVendaAsync(1, 10));

        Assert.Contains("Estoque insuficiente", exception.Message);
    }

    [Fact]
    public async Task RealizarVenda_Sucesso_DeveDebitarEstoque()
    {
        // ARRANGE
        var livro = new Livro { Id = 1, Titulo = "Clean Code", Preco = 100, Estoque = 10 };
        
        _livroRepoMock.Setup(repo => repo.ObterPorIdAsync(1))
            .ReturnsAsync(livro);

        // ACT
        // Compra 2 livros
        var venda = await _service.RealizarVendaAsync(1, 2);

        // ASSERT
        Assert.NotNull(venda);
        Assert.Equal(200, venda.ValorTotal); // 2 * 100
        Assert.Equal(8, livro.Estoque); // 10 - 2

        // Verifica se o método AdicionarAsync do repositório de vendas foi chamado 1 vez
        _vendaRepoMock.Verify(repo => repo.AdicionarAsync(It.IsAny<Venda>()), Times.Once);
        
        // Verifica se o método AtualizarAsync do repositório de livros foi chamado 1 vez
        _livroRepoMock.Verify(repo => repo.AtualizarAsync(It.IsAny<Livro>()), Times.Once);
    }
}