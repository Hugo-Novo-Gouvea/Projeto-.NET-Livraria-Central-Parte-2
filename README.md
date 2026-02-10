# 📚 Livraria Central - Sistema de Gestão Full Stack

![Status](https://img.shields.io/badge/Status-Concluído-success?style=for-the-badge)

![.NET](https://img.shields.io/badge/.NET-5C2D91?style=for-the-badge&logo=.net&logoColor=white)
![Blazor](https://img.shields.io/badge/Blazor-512BD4?style=for-the-badge&logo=blazor&logoColor=white)
![MudBlazor](https://img.shields.io/badge/MudBlazor-7E6EEF?style=for-the-badge&logo=mui&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-316192?style=for-the-badge&logo=postgresql&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-2496ED?style=for-the-badge&logo=docker&logoColor=white)

> **Uma solução completa para gerenciamento de livrarias, desenvolvida com as tecnologias mais modernas do ecossistema .NET.**

## 💡 Sobre o Projeto

Este projeto é uma aplicação **Full Stack** robusta desenvolvida para simular o ambiente real de uma livraria. Diferente de projetos acadêmicos simples, o objetivo aqui foi criar um sistema funcional com regras de negócio reais, controle de concorrência, autenticação segura e relatórios.



### 🎯 Objetivos
1.  **Portfólio Técnico:** Demonstrar domínio em arquitetura de software, Clean Code e padrões de mercado (.NET 10, Blazor WASM).
2.  **Material Didático:** O repositório contém um **Guia Passo a Passo** (logo abaixo) para desenvolvedores que desejam aprender a construir aplicações reais do zero.

## 🗺️ Roadmap do Projeto

Este repositório representa a **Parte 2** de uma série de estudos avançados. O objetivo é demonstrar a evolução de um software funcional ("Make it Work") para uma solução Enterprise escalável ("Make it Right").

| Fase | Foco | Status | Descrição |
| :--- | :--- | :---: | :--- |
| **Parte 1** | **MVP Funcional** | ✅ | Construção da aplicação completa (Back + Front + Banco), focado em entrega de valor e funcionalidades (Vendas, Auth, PDF, Logs). |
| **Parte 2** | **Arquitetura & Qualidade** | ✅ | Refatoração para **Clean Architecture**, implementação de **Testes Unitários** (xUnit), Padrão Repository e validações avançadas (FluentValidation). |
| **Parte 3** | **Cloud & DevOps** | 🚧 | Migração para **Microsoft Azure**, configuração de Pipeline de **CI/CD** (GitHub Actions), Dockerização e gestão de segredos. |

## 🛠️ Tecnologias Utilizadas

* **Backend:** .NET 10 (Web API), Entity Framework Core.
* **Frontend:** Blazor WebAssembly (SPA), MudBlazor (Material Design).
* **Banco de Dados:** PostgreSQL 18.
* **Segurança:** JWT (JSON Web Tokens), BCrypt (Hash de Senhas).
* **Relatórios:** QuestPDF (Geração de PDFs profissionais).
* **Observabilidade:** Serilog (Logs estruturados e auditoria em arquivo).
* **Deploy:** Configuração pronta para Windows Service (IIS) e Linux (Nginx + Systemd).

## ✨ Funcionalidades Principais

✅ **Dashboard Interativo:** Gráficos de vendas e indicadores de estoque (KPIs) em tempo real.  
✅ **Gestão de Livros:** Cadastro, edição e exclusão com validações de negócio.  
✅ **Ponto de Venda (PDV):** Registro de vendas com cálculo automático e baixa de estoque.  
✅ **Segurança:** Autenticação via Token JWT, proteção de rotas e criptografia.  
✅ **Auditoria:** Logs detalhados de rastreabilidade (ex: "Quem excluiu o livro X?").  
✅ **Relatórios:** Exportação de listagem de estoque em PDF.  

## 📸 Pré-visualização

| Dashboard (KPIs) | Gestão de Estoque |
|:---:|:---:|
| ![Dashboard](img/dashboard.png) | ![Livros](img/tabela.png) |

## 🚀 Quick Start (Como Rodar)

Siga os passos abaixo para executar o projeto em sua máquina local.

### Pré-requisitos
* .NET SDK 10 (ou superior)
* PostgreSQL

### Passo a Passo

1.  **Clone o repositório:**
    ```bash
    git clone https://github.com/seu-usuario/LivrariaCentral.git
    cd LivrariaCentral
    ```

2.  **Configure o Banco de Dados:**
    * Certifique-se que o PostgreSQL está rodando.
    * Abra `src/LivrariaCentral.API/appsettings.json` e ajuste a `ConnectionStrings` com sua senha.

3.  **Crie o Banco (Migrations):**
    ```bash
    cd src/LivrariaCentral.API
    dotnet ef database update
    ```

4.  **Execute a Aplicação:**
    Abra dois terminais.
    
    *Terminal 1 (Backend):*
    ```bash
    cd src/LivrariaCentral.API
    dotnet run
    ```
    
    *Terminal 2 (Frontend):*
    ```bash
    cd src/LivrariaCentral.Web
    dotnet run
    ```

5.  **Acesse o Sistema:**
    * Abra o navegador no endereço indicado pelo Frontend (ex: `http://localhost:xxxx`).
    * **Login Inicial:** Como o sistema é fechado, utilize o Swagger (`/api/auth/registrar`) para criar seu primeiro usuário admin ou insira manualmente no banco.

# 📖 Guia de Desenvolvimento (Passo a Passo)

> **📝 Nota para Estudantes:**
> 
> O conteúdo abaixo serve como um tutorial sequencial para quem deseja replicar este projeto do zero, explicando não apenas o código, mas o **"porquê"** das decisões tomadas.
>
> **Siga as sessões na ordem para garantir o aprendizado.**

 ## 🚀 Sessão 1: Configuração do Ambiente

 ### 1. Infraestrutura

 **Para o Projeto será necessário:**

- **Banco de Dados PostgreSQL 18.**
- **.NET SDK: 10**
- **VIsual Studio Code**

## 🚀 Sessão 2: O "Big Bang" da Arquitetura (Separando Camadas)

 Atualmente, nossa API é "Monolítica": Banco, Regras e Endpoints estão tudo misturado no projeto `LivrariaCentral.API`.
 Vamos refatorar para **Clean Architecture**, dividindo a solução em responsabilidades claras.

 **O Objetivo de hoje:** Criar os novos projetos (`Domain`, `Application`, `Infrastructure`) e mover as Entidades (o coração do sistema) para o lugar certo.

 ### 1. Criando os Novos Projetos (Class Libraries)

 Vamos criar 3 bibliotecas de classes. No terminal, na **raiz da solução** (onde tem o `.sln`):

 ```bash
 # 1. Cria a pasta src se não estiver nela (opcional, mas bom garantir)
 cd src

 # 2. Camada DOMAIN (O Coração - Não depende de ninguém)
 dotnet new classlib -n LivrariaCentral.Domain

 # 3. Camada APPLICATION (Casos de Uso - Depende do Domain)
 dotnet new classlib -n LivrariaCentral.Application

 # 4. Camada INFRASTRUCTURE (Banco/Externo - Depende do Domain)
 dotnet new classlib -n LivrariaCentral.Infrastructure
 ```

 ### 2. Adicionando à Solução

 Agora avisamos o Visual Studio que esses projetos fazem parte do `LivrariaCentral.sln`.

 ```bash
 cd .. # Volte para a raiz onde está o arquivo .sln

 dotnet sln add src/LivrariaCentral.Domain/LivrariaCentral.Domain.csproj
 dotnet sln add src/LivrariaCentral.Application/LivrariaCentral.Application.csproj
 dotnet sln add src/LivrariaCentral.Infrastructure/LivrariaCentral.Infrastructure.csproj
 ```

 ### 3. Configurando as Referências (Quem vê Quem)

 Precisamos amarrar os projetos. A regra é: **O Domain não conhece ninguém. Todo mundo conhece o Domain.**

 ```bash
 # Infrastructure enxerga Domain
 dotnet add src/LivrariaCentral.Infrastructure/LivrariaCentral.Infrastructure.csproj reference src/LivrariaCentral.Domain/LivrariaCentral.Domain.csproj

 # Application enxerga Domain
 dotnet add src/LivrariaCentral.Application/LivrariaCentral.Application.csproj reference src/LivrariaCentral.Domain/LivrariaCentral.Domain.csproj

 # API enxerga Application e Infrastructure (e Domain por tabela)
 dotnet add src/LivrariaCentral.API/LivrariaCentral.API.csproj reference src/LivrariaCentral.Application/LivrariaCentral.Application.csproj
 dotnet add src/LivrariaCentral.API/LivrariaCentral.API.csproj reference src/LivrariaCentral.Infrastructure/LivrariaCentral.Infrastructure.csproj
 dotnet add src/LivrariaCentral.API/LivrariaCentral.API.csproj reference src/LivrariaCentral.Domain/LivrariaCentral.Domain.csproj
 ```

 ### 4. Migrando as Entidades (Mover Arquivos)

 Agora vamos mover as classes `Livro`, `Usuario` e `Venda` da API para o **Domain**.

 1.  **Exclua** a pasta `src/LivrariaCentral.Domain/Class1.cs` (arquivo padrão inútil).
 2.  **Crie** a pasta `Entities` dentro de `src/LivrariaCentral.Domain`.
 3.  **Mova** os arquivos da pasta `src/LivrariaCentral.API/Models/` para `src/LivrariaCentral.Domain/Entities/`.

 > **⚠️ Atenção:** Não mova os DTOs (`UsuarioDTO`, `DashboardDados`) agora. Eles ficam na API por enquanto. Mova apenas as entidades de banco (`Livro.cs`, `Usuario.cs`, `Venda.cs`).

 ### 5. Ajustando os Namespaces (Refatoração)

 Agora os arquivos estão no lugar certo, mas o código dentro deles ainda diz que eles pertencem à API (`namespace LivrariaCentral.API.Models`). Precisamos corrigir para o novo endereço.

 **Abra cada arquivo movido (`Livro.cs`, `Usuario.cs`, `Venda.cs`) na pasta Domain e altere a primeira linha:**

 **De:**
 ```csharp
 namespace LivrariaCentral.API.Models;
 ```
 **Para:**
 ```csharp
 namespace LivrariaCentral.Domain.Entities;
 ```

 ### 6. Corrigindo a API (Quebrou tudo!)

 Como movemos os arquivos e mudamos o nome do namespace, a API vai começar a dar erro dizendo que não encontra `Livro` ou `Usuario`. Vamos corrigir as referências.

 **A. No `AppDbContext.cs` (`src/LivrariaCentral.API/Data/`):**

 Troque o `using` antigo pelo novo:

 ```csharp
 using Microsoft.EntityFrameworkCore;
 // using LivrariaCentral.API.Models; <--- APAGUE ESTA LINHA
 using LivrariaCentral.Domain.Entities; // <--- ADICIONE ESTA LINHA

 namespace LivrariaCentral.API.Data;
 // ... resto do código
 ```

 **B. Nos Controllers (`LivrosController`, `VendasController`, `AuthController`, `RelatoriosController`):**

 Você verá sublinhados vermelhos indicando erro nas classes `Livro`, `Venda` e `Usuario`. Em todos esses arquivos, adicione o using no topo:

 ```csharp
 using LivrariaCentral.Domain.Entities;
 ```

 **C. Limpeza Final:**
 Se a pasta `src/LivrariaCentral.API/Models` ficou vazia (ou só com DTOs), pode manter os DTOs lá por enquanto. Se algum arquivo `.cs` das entidades (Livro, Venda) ainda estiver lá duplicado, apague-o para não dar conflito.

 ### 7. Testando o "Big Bang"

 Se tudo deu certo, a estrutura de pastas mudou, mas o sistema deve continuar funcionando exatamente igual.

 1.  Rode a API:
     ```bash
     dotnet run --project src/LivrariaCentral.API
     ```
 2.  Se compilar sem erros vermelhos no terminal e a API subir (`Now listening on...`), parabéns! Você acabou de implementar a base da **Clean Architecture**.

 ## 🚀 Sessão 3: O Padrão Repository (O Fim do DbContext na Controller)

 Vamos tirar a lógica de banco de dados de dentro da API e colocá-la na camada de Infraestrutura, protegida por uma Interface no Domain.

 ### 1. Preparando a Infraestrutura (Pacotes)

 Como movemos a responsabilidade de banco para o projeto `Infrastructure`, precisamos instalar o Entity Framework nele.

 Rode no terminal (na raiz da solução):

 ```bash
 dotnet add src/LivrariaCentral.Infrastructure/LivrariaCentral.Infrastructure.csproj package Microsoft.EntityFrameworkCore
 dotnet add src/LivrariaCentral.Infrastructure/LivrariaCentral.Infrastructure.csproj package Npgsql.EntityFrameworkCore.PostgreSQL
 ```

 ### 2. Movendo o DbContext (A Ponte do Banco)

 O `AppDbContext` é quem conecta no banco. Ele pertence à infraestrutura, não à API.

 1.  **Crie** a pasta `Data` dentro de `src/LivrariaCentral.Infrastructure`.
 2.  **Mova** o arquivo `AppDbContext.cs` da API (`src/LivrariaCentral.API/Data/`) para a nova pasta na Infra (`src/LivrariaCentral.Infrastructure/Data/`).
 3.  **Abra** o arquivo movido e ajuste o namespace (primeira linha):

 ```csharp
 namespace LivrariaCentral.Infrastructure.Data; // <--- Mude de API para Infrastructure

 using Microsoft.EntityFrameworkCore;
 using LivrariaCentral.Domain.Entities;

 public class AppDbContext : DbContext
 {
     public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

     public DbSet<Livro> Livros { get; set; }
     public DbSet<Venda> Vendas { get; set; }
     public DbSet<Usuario> Usuarios { get; set; }
 }
 ```

 ### 3. Criando a Interface (Contrato no Domain)

 O Domain vai dizer: "Eu preciso de alguém que salve livros", mas não importa *como* ou *onde* (SQL, Arquivo, Nuvem).

 1.  **Crie** a pasta `Interfaces` dentro de `src/LivrariaCentral.Domain`.
 2.  **Crie** o arquivo `ILivroRepository.cs`:

 ```csharp
 using LivrariaCentral.Domain.Entities;

 namespace LivrariaCentral.Domain.Interfaces;

 public interface ILivroRepository
 {
     Task<IEnumerable<Livro>> ObterTodosAsync();
     Task<Livro?> ObterPorIdAsync(int id);
     Task<Livro> AdicionarAsync(Livro livro);
     Task AtualizarAsync(Livro livro);
     Task RemoverAsync(int id);
 }
 ```

 ### 4. Implementando o Repositório (Mão na Massa na Infra)

 Agora vamos criar a classe que realmente faz o trabalho sujo usando o `AppDbContext`.

 1.  **Crie** a pasta `Repositories` dentro de `src/LivrariaCentral.Infrastructure`.
 2.  **Crie** o arquivo `LivroRepository.cs`:

 ```csharp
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
 ```

 ### 5. Configurando a Injeção de Dependência (API)

 Precisamos ensinar a API a usar essas novas classes.

 **Abra o arquivo `src/LivrariaCentral.API/Program.cs` e faça as seguintes alterações:**

 1.  Adicione os `usings` novos no topo:
 ```csharp
 using LivrariaCentral.Infrastructure.Data; // Onde está o DbContext agora
 using LivrariaCentral.Infrastructure.Repositories; // Implementação
 using LivrariaCentral.Domain.Interfaces; // Contrato
 // Apague "using LivrariaCentral.API.Data;" se tiver
 ```

 2.  Registre o Repositório (logo após configurar o banco):
 ```csharp
 builder.Services.AddDbContext<AppDbContext>(options =>
     options.UseNpgsql(connectionString));

 // ADICIONE ISSO:
 builder.Services.AddScoped<ILivroRepository, LivroRepository>();
 ```

 ### 6. Refatorando a Controller (O Gran Finale)

 Agora vamos limpar a Controller. Ela não vai mais usar `AppDbContext`.

 **Abra `src/LivrariaCentral.API/Controllers/LivrosController.cs` e substitua pelo código abaixo:**

 ```csharp
 using Microsoft.AspNetCore.Mvc;
 using LivrariaCentral.Domain.Entities;
 using LivrariaCentral.Domain.Interfaces;
 using Microsoft.AspNetCore.Authorization;

 namespace LivrariaCentral.API.Controllers;

 [Route("api/[controller]")]
 [ApiController]
 [Authorize]
 public class LivrosController : ControllerBase
 {
     // Não usamos mais o _context aqui! Usamos a Interface.
     private readonly ILivroRepository _repository;
     private readonly ILogger<LivrosController> _logger;

     public LivrosController(ILivroRepository repository, ILogger<LivrosController> logger)
     {
         _repository = repository;
         _logger = logger;
     }

     [HttpGet]
     public async Task<ActionResult<IEnumerable<Livro>>> GetLivros()
     {
         var livros = await _repository.ObterTodosAsync();
         return Ok(livros);
     }

     [HttpGet("{id}")]
     public async Task<ActionResult<Livro>> GetLivro(int id)
     {
         var livro = await _repository.ObterPorIdAsync(id);
         if (livro == null) return NotFound();
         return livro;
     }

     [HttpPost]
     public async Task<ActionResult<Livro>> PostLivro(Livro livro)
     {
         await _repository.AdicionarAsync(livro);
         
         _logger.LogInformation("Livro cadastrado: {Titulo}", livro.Titulo);
         
         return CreatedAtAction(nameof(GetLivro), new { id = livro.Id }, livro);
     }

     [HttpPut("{id}")]
     public async Task<IActionResult> PutLivro(int id, Livro livro)
     {
         if (id != livro.Id) return BadRequest();
         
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
 ```

 ### 7. Corrigindo Erros de Compilação (Ajuste Temporário)

 Como mudamos o `AppDbContext` de lugar, os controllers que ainda não refatoramos (`Vendas`, `Auth`, `Dashboard`, `Relatorios`) vão dar erro de compilação porque não acham mais o banco.

 **Precisamos corrigir isso antes de rodar as migrations.**

 Abra os arquivos abaixo e troque a linha `using LivrariaCentral.API.Data;` por `using LivrariaCentral.Infrastructure.Data;`:

 * `src/LivrariaCentral.API/Controllers/VendasController.cs`
 * `src/LivrariaCentral.API/Controllers/AuthController.cs`
 * `src/LivrariaCentral.API/Controllers/DashboardController.cs`
 * `src/LivrariaCentral.API/Controllers/RelatoriosController.cs`

 ### 8. Recriando as Migrations (Reset do Banco)

 Como mudamos a estrutura do projeto, precisamos resetar o sistema de migrations.

 1.  **Exclua** a pasta `Migrations` dentro de `src/LivrariaCentral.API` (se ainda existir).
 2.  **No terminal**, rode o comando para criar a migration baseada na nova estrutura:

 ```bash
 dotnet ef migrations add RefatoracaoArquitetura --project src/LivrariaCentral.Infrastructure --startup-project src/LivrariaCentral.API
 ```

 > **⚠️ AVISO DE ERRO 1:**
 > É normal aparecer uma mensagem vermelha `[FTL] A aplicação falhou ao iniciar! Microsoft.Extensions.Hosting.HostAbortedException`.
 > Isso não é um erro real, é apenas o EF desligando a API após ler as configurações. Se a última linha for `Done.`, funcionou!

 3.  **Atualizando o Banco (Com Reset):**
     Se você rodar o update direto, vai receber o erro `42P07: relação "Livros" já existe`, porque o banco antigo ainda está lá.

     Vamos limpar o banco antigo e recriar o novo alinhado:

 ```bash
 # 1. Apaga o banco antigo (digite 'y' se pedir confirmação)
 dotnet ef database drop --project src/LivrariaCentral.Infrastructure --startup-project src/LivrariaCentral.API --force

 # 2. Cria o banco novo limpo
 dotnet ef database update --project src/LivrariaCentral.Infrastructure --startup-project src/LivrariaCentral.API
 ```

 ### 9. Testando

 1.  Rode a API: `dotnet run --project src/LivrariaCentral.API`
 2.  Teste no Swagger ou no Frontend (Lembre-se: o banco foi resetado, então os dados sumiram. Cadastre um novo usuário e livros).
 3.  Tudo deve funcionar igual, mas agora seu código segue os padrões de grandes empresas! 🏅

  ## 🚀 Sessão 4: Camada de Aplicação (Services e Regras de Negócio)

 O objetivo agora é tirar a inteligência do Controller e passá-la para um Serviço.
 O Controller deve ser apenas um "recepcionista" (recebe o pedido e devolve a resposta). Quem trabalha é o **Service**.

 ### 1. Criando o Repositório de Vendas

 O Service vai precisar salvar a venda no banco. Como estamos usando Repositórios, precisamos criar um para a tabela `Vendas` também.

 **A. Crie a Interface no Domain:**
 Arquivo: `src/LivrariaCentral.Domain/Interfaces/IVendaRepository.cs`

 ```csharp
 using LivrariaCentral.Domain.Entities;

 namespace LivrariaCentral.Domain.Interfaces;

 public interface IVendaRepository
 {
     Task AdicionarAsync(Venda venda);
 }
 ```

 **B. Crie a Implementação na Infra:**
 Arquivo: `src/LivrariaCentral.Infrastructure/Repositories/VendaRepository.cs`

 ```csharp
 using LivrariaCentral.Domain.Entities;
 using LivrariaCentral.Domain.Interfaces;
 using LivrariaCentral.Infrastructure.Data;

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
 }
 ```

 ### 2. Criando a Interface do Serviço (Application)

 Agora vamos criar o contrato do nosso serviço de vendas.

 1.  **Crie** a pasta `Interfaces` dentro de `src/LivrariaCentral.Application`.
 2.  **Crie** o arquivo `IVendaService.cs` dentro dela:

 ```csharp
 using LivrariaCentral.Domain.Entities;

 namespace LivrariaCentral.Application.Interfaces;

 public interface IVendaService
 {
     Task<Venda> RealizarVendaAsync(int livroId, int quantidade);
 }
 ```

 ### 3. Implementando a Lógica de Negócio (Application)

 Aqui é onde a mágica acontece. Vamos mover toda aquela lógica de "Verificar Estoque" e "Calcular Preço" para cá.

 1.  **Crie** a pasta `Services` dentro de `src/LivrariaCentral.Application`.
 2.  **Crie** o arquivo `VendaService.cs` dentro dela.

 Observe como este serviço coordena dois repositórios: ele busca o livro, valida, cria a venda e atualiza o estoque.

 ```csharp
 using LivrariaCentral.Application.Interfaces;
 using LivrariaCentral.Domain.Entities;
 using LivrariaCentral.Domain.Interfaces;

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
             throw new Exception("Livro não encontrado.");

         // 2. Valida Estoque
         if (livro.Estoque < quantidade)
             throw new Exception($"Estoque insuficiente. Restam apenas {livro.Estoque}.");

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
 }
 ```

 ### 4. Injeção de Dependência (API)

 Precisamos avisar a API que essas novas classes existem.

 **Abra `src/LivrariaCentral.API/Program.cs` e atualize:**

 1.  **Adicione os novos Usings no topo:**
 ```csharp
 using LivrariaCentral.Application.Interfaces;
 using LivrariaCentral.Application.Services;
 ```

 2.  **Atualize a parte de registros (AddScoped):**

 ```csharp
 // --- INJEÇÃO DE DEPENDÊNCIA ---

 // Repositórios (Infra)
 builder.Services.AddScoped<ILivroRepository, LivroRepository>();
 builder.Services.AddScoped<IVendaRepository, VendaRepository>(); // <--- NOVO

 // Services (Application)
 builder.Services.AddScoped<IVendaService, VendaService>(); // <--- NOVO
 ```

 ### 5. Limpando o VendasController (Refatoração Final)

 Agora vamos apagar aquele monte de código do Controller e usar apenas o Service.

 **Abra `src/LivrariaCentral.API/Controllers/VendasController.cs` e substitua TUDO por:**

 ```csharp
 using Microsoft.AspNetCore.Mvc;
 using Microsoft.AspNetCore.Authorization;
 using LivrariaCentral.Domain.Entities;
 using LivrariaCentral.Application.Interfaces; // <--- Usa o Service agora

 namespace LivrariaCentral.API.Controllers;

 [ApiController]
 [Route("api/vendas")]
 [Authorize]
 public class VendasController : ControllerBase
 {
     private readonly IVendaService _vendaService;
     private readonly ILogger<VendasController> _logger;

     public VendasController(IVendaService vendaService, ILogger<VendasController> logger)
     {
         _vendaService = vendaService;
         _logger = logger;
     }

     [HttpPost]
     public async Task<IActionResult> RealizarVenda(Venda novaVenda)
     {
         try
         {
             // O Controller apenas repassa o pedido para o Service
             var vendaRealizada = await _vendaService.RealizarVendaAsync(novaVenda.LivroId, novaVenda.Quantidade);

             _logger.LogInformation("Venda realizada com sucesso: ID {Id}", vendaRealizada.Id);

             return Ok(new { mensagem = "Venda realizada com sucesso!" });
         }
         catch (Exception ex)
         {
             _logger.LogWarning(ex.Message);
             // Se o Service lançar erro (ex: "Sem estoque"), devolvemos BadRequest (400)
             return BadRequest(ex.Message);
         }
     }

     // O endpoint GetVendas (Histórico) continua quebrado/temporário por enquanto.
     // Vamos corrigi-lo na próxima sessão quando falarmos de DTOs.
     // Se quiser, pode comentar o método GetVendas abaixo se ele estiver dando erro, 
     // ou manter como está apenas para compilar.
 }
 ```

 ### 6. Testando

 1.  Rode a API: `dotnet run --project src/LivrariaCentral.API`
 2.  **Importante:** Como resetamos o banco na sessão anterior, você precisa cadastrar um usuário e um livro novo antes de tentar vender.
 3.  Tente fazer uma venda pelo Frontend.

 Se funcionar, parabéns! Agora sua lógica de vendas está segura, isolada e desacoplada do banco e da web. 🚀

  ## 🚀 Sessão 5: DTOs e AutoMapper (Protegendo os Dados)

 Atualmente, nossa API retorna as classes `Livro` e `Venda` diretamente do banco de dados.
 Isso é ruim porque expõe a estrutura interna do banco e dificulta a evolução do sistema.

 Vamos criar objetos específicos para transporte de dados (**DTOs**) e usar o **AutoMapper** para converter automaticamente de `Entidade` -> `DTO`.

 ### 1. Instalando o AutoMapper

 Precisamos de duas bibliotecas: uma no Core (Application) para definir os mapas, e uma na API para injeção de dependência.

 Rode no terminal (na raiz):

 ```bash
 # 1. Instala AutoMapper v12 no Application (Onde ficam os Profiles)
 dotnet add src/LivrariaCentral.Application/LivrariaCentral.Application.csproj package AutoMapper --version 12.0.1

 # 2. Instala a Extensão v12 na API (Isso já puxa o AutoMapper v12 automaticamente para a API)
dotnet add src/LivrariaCentral.API/LivrariaCentral.API.csproj package AutoMapper.Extensions.Microsoft.DependencyInjection --version 12.0.1
 ```

 ### 2. Criando os DTOs (Application)

 Vamos criar as classes que definem o que o usuário **vê** e o que o usuário **envia**.

 1.  **Crie** a pasta `DTOs` dentro de `src/LivrariaCentral.Application`.
 2.  **Crie** os arquivos abaixo dentro dessa pasta:

 **Arquivo:** `LivroDTO.cs` (O que a API devolve)
 ```csharp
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
 ```

 **Arquivo:** `LivroCreateDTO.cs` (O que a API recebe para cadastrar)
 ```csharp
 using System.ComponentModel.DataAnnotations;

 namespace LivrariaCentral.Application.DTOs;

 public class LivroCreateDTO
 {
     [Required(ErrorMessage = "O título é obrigatório")]
     public string Titulo { get; set; } = string.Empty;

     [Required(ErrorMessage = "O autor é obrigatório")]
     public string Autor { get; set; } = string.Empty;

     [Range(0.01, 10000, ErrorMessage = "O preço deve ser maior que zero")]
     public decimal Preco { get; set; }

     [Range(0, 10000, ErrorMessage = "Estoque inválido")]
     public int Estoque { get; set; }
 }
 ```

 **Arquivo:** `VendaDTO.cs` (Para o Histórico)
 ```csharp
 namespace LivrariaCentral.Application.DTOs;

 public class VendaDTO
 {
     public int Id { get; set; }
     public string LivroTitulo { get; set; } = string.Empty; // Já formatado com o nome!
     public int Quantidade { get; set; }
     public decimal ValorTotal { get; set; }
     public DateTime DataVenda { get; set; }
 }
 ```

 ### 3. Configurando os Mapas (Application)

 Primeiro altere LivrariaCVentral.Domain/Entities/Livro.cs para?

 ```csharp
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
 ```
 
 
 Agora vamos ensinar o AutoMapper a converter `Livro` em `LivroDTO` e vice-versa.

 1.  **Crie** a pasta `Mappings` dentro de `src/LivrariaCentral.Application`.
 2.  **Crie** o arquivo `MappingProfile.cs`:

 ```csharp
 using AutoMapper;
 using LivrariaCentral.Application.DTOs;
 using LivrariaCentral.Domain.Entities;

 namespace LivrariaCentral.Application.Mappings;

 public class MappingProfile : Profile
 {
     public MappingProfile()
     {
         // Livro -> LivroDTO (Saída)
         CreateMap<Livro, LivroDTO>().ReverseMap();

         // LivroCreateDTO -> Livro (Entrada)
         CreateMap<LivroCreateDTO, Livro>();

         // Venda -> VendaDTO (Histórico)
         // Aqui usamos o "ForMember" para preencher o nome do livro vindo da navegação
         CreateMap<Venda, VendaDTO>()
             .ForMember(dest => dest.LivroTitulo, opt => opt.MapFrom(src => src.Livro != null ? src.Livro.Titulo : "Desconhecido"));
     }
 }
 ```

 ### 4. Registrando na API (Program.cs)

 Avise a API para carregar esses mapas.

 **Abra `src/LivrariaCentral.API/Program.cs` e adicione:**

 ```csharp
 // ... outros builders ...

 // Adiciona o AutoMapper (Ele escaneia a camada de Application procurando perfis)
 builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

 var app = builder.Build();
 ```

 ### 5. Refatorando LivrosController (Usando DTOs)

 Agora vamos mudar a Controller para nunca mais ver a Entidade `Livro` diretamente.

 **Abra `src/LivrariaCentral.API/Controllers/LivrosController.cs`:**

 1.  Adicione `using AutoMapper;` e `using LivrariaCentral.Application.DTOs;`.
 2.  Injete o `IMapper` no construtor.
 3.  Atualize os métodos (veja o código completo abaixo):

 ```csharp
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
 ```

 ### 6. O Retorno do Histórico (Vendas)

 Lembra que deixamos o `GetVendas` quebrado na Sessão 4? Vamos consertá-lo agora.
 Para listar as vendas com o nome do livro, precisamos fazer um **Join** no repositório.

 **A. Atualize a Interface `IVendaRepository` (Domain):**
 Adicione o método de leitura.
 ```csharp
 Task<IEnumerable<Venda>> ObterTodasComLivrosAsync();
 ```

 **B. Atualize o Repositório `VendaRepository` (Infra):**
 Implemente o Join usando Entity Framework.
 ```csharp
 using Microsoft.EntityFrameworkCore;
 
 public async Task<IEnumerable<Venda>> ObterTodasComLivrosAsync()
 {
     // O "Include" faz o JOIN automático com a tabela de Livros
     return await _context.Vendas
         .Include(v => v.Livro) 
         .OrderByDescending(v => v.DataVenda)
         .ToListAsync();
 }
 ```
 *Nota: Você vai precisar adicionar `using Microsoft.EntityFrameworkCore;` no topo.*

 **C. Atualize o Service `IVendaService` e `VendaService` (Application):**
 Adicione o método `ObterHistoricoAsync` que apenas chama o repositório.

 *No Interface:* `Task<IEnumerable<Venda>> ObterHistoricoAsync();`
 *No Service:* `public async Task<IEnumerable<Venda>> ObterHistoricoAsync() => await _vendaRepository.ObterTodasComLivrosAsync();`

 **D. Atualize o `VendasController` (API):**

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using LivrariaCentral.Domain.Entities;
using LivrariaCentral.Application.Interfaces;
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
    public async Task<IActionResult> RealizarVenda(Venda novaVenda)
    {
        try
        {
            // O Controller apenas repassa o pedido para o Service
            var vendaRealizada = await _vendaService.RealizarVendaAsync(novaVenda.LivroId, novaVenda.Quantidade);

            _logger.LogInformation("Venda realizada com sucesso: ID {Id}", vendaRealizada.Id);

            return Ok(new { mensagem = "Venda realizada com sucesso!" });
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex.Message);
            // Se o Service lançar erro (ex: "Sem estoque"), devolvemos BadRequest (400)
            return BadRequest(ex.Message);
        }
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
 ```
 *Não esqueça de injetar o `IMapper` no construtor do VendasController também!*

 ### 7. Testando

 1.  Rode a API.
 2.  O Frontend deve continuar funcionando, mas agora o Backend está "Blindado".
 3.  Tente cadastrar um livro com preço negativo pelo Swagger (PostLivro). O `LivroCreateDTO` vai barrar antes mesmo de chegar no código, retornando erro 400 automaticamente. Isso é validação via DTO!

  ## 🚀 Sessão 6: Validações Avançadas (FluentValidation)

 Atualmente, nossas regras de validação (como "Título obrigatório") estão "sujando" os arquivos de DTO.
 Se a regra mudar, temos que mexer no DTO. Vamos separar isso usando o padrão **FluentValidation**.

 ### 1. Instalando os Pacotes

 Precisamos de dois pacotes:
 1. A biblioteca de validação no projeto `Application`.
 2. A integração automática com o ASP.NET Core no projeto `API`.

 Rode no terminal:

 ```bash
 # Instala a biblioteca de validação onde ficam as regras
 dotnet add src/LivrariaCentral.Application/LivrariaCentral.Application.csproj package FluentValidation

 # Instala a integração automática para a API
 dotnet add src/LivrariaCentral.API/LivrariaCentral.API.csproj package FluentValidation.AspNetCore
 ```

 ### 2. Criando o DTO de Venda (Uma Pequena Correção)

 Percebemos que na sessão anterior o `VendasController` ainda estava recebendo a Entidade `Venda` direto. Vamos criar um DTO para cadastro de venda para podermos validá-lo.

 **Crie o arquivo:** `src/LivrariaCentral.Application/DTOs/VendaCreateDTO.cs`

 ```csharp
 namespace LivrariaCentral.Application.DTOs;

 public class VendaCreateDTO
 {
     public int LivroId { get; set; }
     public int Quantidade { get; set; }
 }
 ```

 ### 3. Criando os Validadores (Application)

 Vamos criar uma pasta para guardar as regras. Assim, o DTO fica limpo (só dados) e o Validator fica com a lógica.

 1.  **Crie** a pasta `Validators` dentro de `src/LivrariaCentral.Application`.
 2.  **Crie** o arquivo `LivroCreateValidator.cs`:

 ```csharp
 using FluentValidation;
 using LivrariaCentral.Application.DTOs;

 namespace LivrariaCentral.Application.Validators;

 public class LivroCreateValidator : AbstractValidator<LivroCreateDTO>
 {
     public LivroCreateValidator()
     {
         RuleFor(x => x.Titulo)
             .NotEmpty().WithMessage("O título é obrigatório.")
             .Length(3, 100).WithMessage("O título deve ter entre 3 e 100 caracteres.");

         RuleFor(x => x.Autor)
             .NotEmpty().WithMessage("O autor é obrigatório.");

         RuleFor(x => x.Preco)
             .GreaterThan(0).WithMessage("O preço deve ser maior que zero.");

         RuleFor(x => x.Estoque)
             .GreaterThanOrEqualTo(0).WithMessage("O estoque não pode ser negativo.");
     }
 }
 ```

 3.  **Crie** o arquivo `VendaCreateValidator.cs` na mesma pasta:

 ```csharp
 using FluentValidation;
 using LivrariaCentral.Application.DTOs;

 namespace LivrariaCentral.Application.Validators;

 public class VendaCreateValidator : AbstractValidator<VendaCreateDTO>
 {
     public VendaCreateValidator()
     {
         RuleFor(x => x.LivroId)
             .GreaterThan(0).WithMessage("Informe um ID de livro válido.");

         RuleFor(x => x.Quantidade)
             .GreaterThan(0).WithMessage("A quantidade deve ser pelo menos 1.")
             .LessThan(100).WithMessage("Você só pode comprar até 100 livros por vez.");
     }
 }
 ```

 ### 4. Limpando os DTOs (Removendo Data Annotations)

 Agora que temos os validadores, podemos limpar o `LivroCreateDTO` antigo.

 **Abra** `src/LivrariaCentral.Application/DTOs/LivroCreateDTO.cs` e **remova** todos os `[Required]`, `[Range]` e os usings do `System.ComponentModel...`.

 Ele deve ficar assim, limpinho:

 ```csharp
 namespace LivrariaCentral.Application.DTOs;

 public class LivroCreateDTO
 {
     public string Titulo { get; set; } = string.Empty;
     public string Autor { get; set; } = string.Empty;
     public decimal Preco { get; set; }
     public int Estoque { get; set; }
 }
 ```

 ### 5. Registrando na API (Program.cs)

 Precisamos configurar a API para usar o FluentValidation automaticamente. Quando chegar um JSON, ele vai validar antes de entrar no Controller.

 **Abra `src/LivrariaCentral.API/Program.cs` e adicione:**

 1.  Adicione os Usings no topo:
 ```csharp
 using FluentValidation;
 using FluentValidation.AspNetCore;
 using LivrariaCentral.Application.Validators; // Para achar os validadores
 ```

 2.  Atualize a configuração dos serviços (logo após o AddAutoMapper):

 ```csharp
 // ... AddAutoMapper ...

 // [NOVO] Configuração do FluentValidation
 builder.Services.AddFluentValidationAutoValidation(); // Habilita validação automática nos Controllers
 builder.Services.AddValidatorsFromAssemblyContaining<LivroCreateValidator>(); // Registra todos os validadores que estão no mesmo projeto do LivroCreateValidator

 var app = builder.Build();
 ```

 ### 6. Atualizando o VendasController

 Como criamos o `VendaCreateDTO`, precisamos atualizar o Controller para usar ele.

 **Abra `src/LivrariaCentral.API/Controllers/VendasController.cs`:**

 1.  Mude o método `RealizarVenda` para receber o DTO em vez da Entidade.

 ```csharp
     [HttpPost]
     public async Task<IActionResult> RealizarVenda(VendaCreateDTO vendaDto) // <--- Mudou aqui
     {
         try
         {
             // O Controller recebe o DTO e passa os dados para o Service
             var vendaRealizada = await _vendaService.RealizarVendaAsync(vendaDto.LivroId, vendaDto.Quantidade);

             _logger.LogInformation("Venda realizada com sucesso: ID {Id}", vendaRealizada.Id);

             return Ok(new { mensagem = "Venda realizada com sucesso!" });
         }
         catch (Exception ex)
         {
             _logger.LogWarning(ex.Message);
             return BadRequest(ex.Message);
         }
     }
 ```

 ### 7. Testando

 1.  Rode a API (`dotnet run`).
 2.  Vá no Swagger (ou Frontend).
 3.  Tente cadastrar um Livro com **Título vazio** ou **Preço zero**.
 4.  Tente fazer uma Venda com **Quantidade 0** ou **Quantidade 101**.

 **Resultado Esperado:** A API deve retornar erro `400 Bad Request` automaticamente com as mensagens que definimos no Validator ("O título é obrigatório", etc.), sem nem entrar no código do Controller.

 Isso é validação profissional! O código fica limpo e as regras ficam centralizadas. 🛡️

  ## 🚀 Sessão 7: Tratamento Global de Erros (Middleware)

 O objetivo hoje é centralizar o tratamento de exceções.

 Se o usuário tentar comprar mais livros do que o estoque permite, isso é uma **Regra de Negócio** (Erro 400).
 Se o banco de dados cair, isso é um **Erro de Servidor** (Erro 500).

 Vamos ensinar a API a diferenciar isso automaticamente.

 ### 1. Criando a Exceção Personalizada (Domain)

 Primeiro, precisamos diferenciar um "erro planejado" (ex: estoque baixo) de um "erro acidental" (ex: bug no código).

 1.  **Crie** a pasta `Exceptions` dentro de `src/LivrariaCentral.Domain`.
 2.  **Crie** o arquivo `RegraNegocioException.cs`:

 ```csharp
 namespace LivrariaCentral.Domain.Exceptions;

 public class RegraNegocioException : Exception
 {
     public RegraNegocioException(string message) : base(message)
     {
     }
 }
 ```

 ### 2. Atualizando o Service (Application)

 Agora vamos usar essa exceção no nosso serviço de vendas.

 **Abra** `src/LivrariaCentral.Application/Services/VendaService.cs`.

 Troque os `throw new Exception(...)` por `throw new RegraNegocioException(...)`.
 Não esqueça de adicionar o `using LivrariaCentral.Domain.Exceptions;` no topo.

 O código deve ficar assim nas validações:

 ```csharp
 using LivrariaCentral.Domain.Exceptions;
 
 // ...
 if (livro == null) 
     throw new RegraNegocioException("Livro não encontrado.");

 if (livro.Estoque < quantidade)
     throw new RegraNegocioException($"Estoque insuficiente. Restam apenas {livro.Estoque}.");
 // ...
 ```

 ### 3. Criando o Middleware (API)

 Aqui acontece a mágica. Vamos criar uma classe que intercepta **todas** as requisições.

 1.  **Crie** a pasta `Middlewares` dentro de `src/LivrariaCentral.API`.
 2.  **Crie** o arquivo `ErrorMiddleware.cs`:

 ```csharp
 using System.Net;
 using System.Text.Json;
 using LivrariaCentral.Domain.Exceptions;

 namespace LivrariaCentral.API.Middlewares;

 public class ErrorMiddleware
 {
     private readonly RequestDelegate _next;
     private readonly ILogger<ErrorMiddleware> _logger;

     public ErrorMiddleware(RequestDelegate next, ILogger<ErrorMiddleware> logger)
     {
         _next = next;
         _logger = logger;
     }

     public async Task InvokeAsync(HttpContext context)
     {
         try
         {
             // Tenta executar a requisição normalmente
             await _next(context);
         }
         catch (Exception ex)
         {
             // Se der erro, captura e trata aqui
             await HandleExceptionAsync(context, ex);
         }
     }

     private Task HandleExceptionAsync(HttpContext context, Exception exception)
     {
         context.Response.ContentType = "application/json";

         // Padrão: Erro 500 (Interno)
         var code = HttpStatusCode.InternalServerError;
         var message = "Ocorreu um erro interno no servidor.";

         // Se for nossa exceção de negócio, muda para 400 (Bad Request) e mostra a mensagem real
         if (exception is RegraNegocioException)
         {
             code = HttpStatusCode.BadRequest;
             message = exception.Message;
         }
         else
         {
             // Se for erro grave, loga para o desenvolvedor ver
             _logger.LogError(exception, "Erro inesperado");
         }

         context.Response.StatusCode = (int)code;

         var result = JsonSerializer.Serialize(new { mensagem = message });
         return context.Response.WriteAsync(result);
     }
 }
 ```

 ### 4. Registrando o Middleware (Program.cs)

 Precisamos avisar a aplicação para usar esse "escudo" de erros.

 **Abra `src/LivrariaCentral.API/Program.cs`:**

 1.  Adicione o using: `using LivrariaCentral.API.Middlewares;`
 2.  Adicione a linha `app.UseMiddleware<ErrorMiddleware>();` **ANTES** dos controllers e da autenticação. A ordem importa!

 ```csharp
 var app = builder.Build();

 // --- ADICIONE AQUI ---
 app.UseMiddleware<ErrorMiddleware>();
 // ---------------------

 // Configure the HTTP request pipeline.
 if (app.Environment.IsDevelopment())
 {
 // ...
 ```

 ### 5. Limpando os Controllers (Refatoração Final)

 Agora podemos remover o `try-catch` feio dos controllers. Se o Service lançar erro, o Middleware pega.

 **Abra `src/LivrariaCentral.API/Controllers/VendasController.cs` e limpe o método `RealizarVenda`:**

 ```csharp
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
 ```

 ### 6. Testando

 1.  Rode a API (`dotnet run`).
 2.  **Teste de Regra de Negócio (Erro 400):** Tente comprar uma quantidade absurda de livros (ex: 5000).
     * O Service vai lançar `RegraNegocioException`.
     * O Middleware vai capturar e retornar JSON `400` com a mensagem "Estoque insuficiente...".
 3.  **Teste de Erro Grave (Erro 500) - Opcional:** Desligue o banco de dados ou force um erro no código.
     * O Middleware vai capturar e retornar JSON `500` com "Ocorreu um erro interno...", protegendo os detalhes técnicos do seu servidor.

 Agora seu sistema é à prova de falhas visuais! 🛡️

  ## 🚀 Sessão 8: Testes Unitários (xUnit + Moq)

 Vamos criar um projeto separado apenas para testes. Ele vai simular situações (Cenários) e verificar se o `VendaService` reage como esperado.

 ### 1. Criando o Projeto de Testes

 Vamos usar o **xUnit**, que é o padrão de mercado para testes em .NET.

 Rode no terminal (na raiz da solução):

 ```bash
 # 1. Cria o projeto de testes
 dotnet new xunit -n LivrariaCentral.Tests -o src/LivrariaCentral.Tests

 # 2. Adiciona à solução
 dotnet sln add src/LivrariaCentral.Tests/LivrariaCentral.Tests.csproj
 ```

 ### 2. Configurando Referências e Pacotes

 O projeto de testes precisa enxergar o `Domain` (Entidades) e o `Application` (Services).
 Também precisamos do **Moq**, uma biblioteca para criar "Repositórios Falsos".

 ```bash
 # Referências do Projeto
 dotnet add src/LivrariaCentral.Tests/LivrariaCentral.Tests.csproj reference src/LivrariaCentral.Application/LivrariaCentral.Application.csproj
 dotnet add src/LivrariaCentral.Tests/LivrariaCentral.Tests.csproj reference src/LivrariaCentral.Domain/LivrariaCentral.Domain.csproj

 # Instala o Moq (Mocking Framework)
 dotnet add src/LivrariaCentral.Tests/LivrariaCentral.Tests.csproj package Moq
 ```

 ### 3. Criando o Teste do VendaService

 Vamos testar 3 cenários:
 1.  **Erro:** Tentar comprar um livro que não existe.
 2.  **Erro:** Tentar comprar mais do que o estoque permite.
 3.  **Sucesso:** Compra válida (deve debitar estoque e salvar venda).

 1.  **Apague** o arquivo `UnitTest1.cs` que foi criado automaticamente em `src/LivrariaCentral.Tests`.
 2.  **Crie** a pasta `Services` dentro de `src/LivrariaCentral.Tests`.
 3.  **Crie** o arquivo `VendaServiceTests.cs` dentro dessa pasta:

 ```csharp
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
 ```

 ### 4. Rodando os Testes

 Agora é a hora da verdade. Vamos ver se sua lógica está blindada.

 Rode no terminal:

 ```bash
 dotnet test
 ```

 ### 5. O Resultado Esperado

 Você deve ver algo assim (verde):

 ```text
 Aprovado!  - Falha:     0, Aprovado:     3, Ignorado:     0, Total:     3
 ```

 Se aparecer isso, parabéns! Você completou a **Fase 2** com honra.
 Seu sistema agora tem:
 1.  Arquitetura Limpa (Domain, App, Infra, API).
 2.  Repositórios desacoplados.
 3.  Services com Regra de Negócio.
 4.  DTOs e AutoMapper.
 5.  Validação Automática (FluentValidation).
 6.  Tratamento de Erros Global.
 7.  Testes Unitários Automatizados.

 Você acabou de transformar um projetinho simples em um **Software Profissional**. 🏅