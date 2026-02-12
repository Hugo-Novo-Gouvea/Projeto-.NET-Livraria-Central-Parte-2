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

 | Fase | Foco | Status | Descrição | Acesso |
 | :--- | :--- | :---: | :--- | :--- |
 | **Parte 1** | **MVP Funcional** | ✅ | Construção da aplicação completa (Back + Front + Banco), focado em entrega de valor e funcionalidades (Vendas, Auth, PDF, Logs). | https://github.com/Hugo-Novo-Gouvea/Projeto-.NET-Livraria-Central-Parte-1
 | **Parte 2** | **Arquitetura & Qualidade** | ✅ | Refatoração para **Clean Architecture**, implementação de **Testes Unitários** (xUnit), Padrão Repository e validações avançadas (FluentValidation). | (Atual)
 | **Parte 3** | **Cloud & DevOps** | 🚧 | Migração para **Microsoft Azure**, configuração de Pipeline de **CI/CD** (GitHub Actions), Dockerização e gestão de segredos. | (Em Breve)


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
     git clone [https://github.com/seu-usuario/LivrariaCentral.git](https://github.com/seu-usuario/LivrariaCentral.git)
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

 Para o Projeto será necessário:

 - Banco de Dados PostgreSQL 18.
 - .NET SDK: 10
 - Visual Studio Code

 ## 🚀 Sessão 2: O "Big Bang" da Arquitetura (Separando Camadas)

 Antes de escrevermos mais código, precisamos mudar a filosofia do projeto. Vamos sair de um **Monolito** (tudo misturado) para uma **Clean Architecture** (tudo organizado).

 > **🧠 Conceito: Por que separar?**
 > Imagine que seu sistema é uma casa. No Monolito, a cozinha, o quarto e o banheiro são o mesmo cômodo. Se o chuveiro quebrar, você molha a cama.
 > Na **Clean Architecture**, construímos paredes. Se o Banco de Dados (Infraestrutura) quebrar, a Regra de Negócio (Domain) continua intacta e segura.

 ### 🧠 Entendendo a Nova Estrutura

 Sua solução vai crescer de **2 Projetos** para **5 Projetos**. Entenda o papel de cada um:

 1.  **📚 LivrariaCentral.Domain (O Coração):** Onde moram as regras que *nunca* mudam (Entidades). Não depende de ninguém.
 2.  **🧠 LivrariaCentral.Application (O Cérebro):** Onde ficam os casos de uso ("Realizar Venda"). Ele comanda o sistema.
 3.  **🏗️ LivrariaCentral.Infrastructure (O Trabalho Braçal):** Detalhes técnicos (Banco de Dados, E-mail).
 4.  **🔌 LivrariaCentral.API (A Porta de Entrada):** Recebe pedidos HTTP e repassa para o Cérebro.
 5.  **💻 LivrariaCentral.Web (O Rosto):** O site que o usuário vê.

 ### 1. Criando os Novos Projetos

 Vamos criar as 3 bibliotecas de classes (Class Libraries) que faltam.

 **No terminal (na raiz da solução), execute:**

 ```bash
 # 1. Acesse a pasta src
 cd src

 # 2. Cria a Camada DOMAIN (O Coração)
 dotnet new classlib -n LivrariaCentral.Domain

 # 3. Cria a Camada APPLICATION (Casos de Uso)
 dotnet new classlib -n LivrariaCentral.Application

 # 4. Cria a Camada INFRASTRUCTURE (O Mundo Externo)
 dotnet new classlib -n LivrariaCentral.Infrastructure
 ```

 ### 2. Adicionando à Solução

 Agora avisamos o Visual Studio que esses projetos novos fazem parte da "família".

 ```bash
 cd .. # Volte para a raiz onde está o arquivo .sln

 dotnet sln add src/LivrariaCentral.Domain/LivrariaCentral.Domain.csproj
 dotnet sln add src/LivrariaCentral.Application/LivrariaCentral.Application.csproj
 dotnet sln add src/LivrariaCentral.Infrastructure/LivrariaCentral.Infrastructure.csproj
 ```

 ### 3. Configurando as Referências (Quem vê Quem)

 > **🧠 Conceito: Referência = Permissão de Uso**
 > Um projeto não enxerga o outro por padrão. Precisamos criar as "pontes" manualmente seguindo a Regra de Ouro da Clean Architecture: **As camadas externas conhecem as internas, mas as internas não conhecem as externas.**

 **No terminal, execute:**

 ```bash
 # 1. INFRASTRUCTURE precisa ver o DOMAIN (para salvar as entidades)
 dotnet add src/LivrariaCentral.Infrastructure/LivrariaCentral.Infrastructure.csproj reference src/LivrariaCentral.Domain/LivrariaCentral.Domain.csproj

 # 2. APPLICATION precisa ver o DOMAIN (para aplicar regras nas entidades)
 dotnet add src/LivrariaCentral.Application/LivrariaCentral.Application.csproj reference src/LivrariaCentral.Domain/LivrariaCentral.Domain.csproj

 # 3. API precisa ver TODOS (para ligar as peças e iniciar o sistema)
 dotnet add src/LivrariaCentral.API/LivrariaCentral.API.csproj reference src/LivrariaCentral.Application/LivrariaCentral.Application.csproj
 dotnet add src/LivrariaCentral.API/LivrariaCentral.API.csproj reference src/LivrariaCentral.Infrastructure/LivrariaCentral.Infrastructure.csproj
 dotnet add src/LivrariaCentral.API/LivrariaCentral.API.csproj reference src/LivrariaCentral.Domain/LivrariaCentral.Domain.csproj
 ```

 ### 4. Migrando as Entidades (Mover Arquivos)

 Nossas classes principais (`Livro`, `Usuario`, `Venda`) estão "presas" na API. Vamos libertá-las para o **Domain**.

 1.  Vá até a pasta `src/LivrariaCentral.Domain`.
 2.  **Exclua** o arquivo `Class1.cs` (arquivo inútil gerado automaticamente).
 3.  **Crie** uma pasta chamada `Entities`.
 4.  **MOVA** os arquivos `Livro.cs`, `Usuario.cs` e `Venda.cs` da pasta `src/LivrariaCentral.API/Models` para `src/LivrariaCentral.Domain/Entities`.
 5.  Pode apagar a pasta `Models` da API se ela ficar vazia (ou mantê-la se tiver DTOs).

 **✅ Checkpoint Visual:**
 Sua estrutura deve estar assim agora:

 ```text
 src/
 ├── LivrariaCentral.API/
 │   └── (Pasta Models agora está vazia ou sem as entidades)
 ├── LivrariaCentral.Domain/
 │   └── Entities/
 │       ├── Livro.cs
 │       ├── Usuario.cs
 │       └── Venda.cs
 ```

 ### 5. Ajustando os Namespaces (Refatoração)

 Os arquivos mudaram de casa, mas o "endereço" (namespace) escrito dentro deles ainda é o antigo.

 **Abra os arquivos `Livro.cs`, `Usuario.cs` e `Venda.cs` (agora no Domain) e altere a primeira linha:**

 ```diff
 - namespace LivrariaCentral.API.Models;
 + namespace LivrariaCentral.Domain.Entities;
 ```

 ### 6. Corrigindo a API (Quebrou tudo!)

 Como movemos os arquivos, a API vai reclamar que não sabe onde eles estão. Vamos ensinar o caminho novo.

 **1. No arquivo `AppDbContext.cs` (na API):**

 ```csharp
 // Remova: using LivrariaCentral.API.Models;
 using LivrariaCentral.Domain.Entities; // <--- Adicione este
 ```

 **2. Nos Controllers (`LivrosController`, `VendasController`, etc):**
 Adicione o novo `using` no topo de todos os arquivos que estiverem com erro vermelho:

 ```csharp
 using LivrariaCentral.Domain.Entities;
 ```
  ## 🚀 Sessão 3: O Padrão Repository (O Fim do DbContext na Controller)

 Vamos tirar a lógica de banco de dados de dentro da API e colocá-la na camada de Infraestrutura, protegida por uma Interface no Domain. Isso nos permite trocar o banco no futuro sem quebrar o resto do sistema.

 > **🧠 Conceito: Padrão Repository**
 > O Repositório funciona como um "estoquista". O Controller não precisa saber como os dados são guardados (se é SQL, arquivo ou nuvem). Ele apenas pede: "Repositório, me dá o livro 5" e o Repositório se vira para buscar.

 ### 1. Preparando a Infraestrutura (Pacotes)

 Como movemos a responsabilidade de banco para o projeto `Infrastructure`, precisamos instalar o Entity Framework nele.

 **Rode no terminal (na raiz da solução):**

 ```bash
 dotnet add src/LivrariaCentral.Infrastructure/LivrariaCentral.Infrastructure.csproj package Microsoft.EntityFrameworkCore
 dotnet add src/LivrariaCentral.Infrastructure/LivrariaCentral.Infrastructure.csproj package Npgsql.EntityFrameworkCore.PostgreSQL
 ```

 > **🤔 Curiosidade: "Cadê o pacote .Design?"**
 > Na Parte 1, instalamos o `Microsoft.EntityFrameworkCore.Design`. Desta vez não precisamos dele na Infraestrutura. Por que?
 > * **O Pacote Design:** São as ferramentas de linha de comando. Elas precisam de um projeto executável (Console ou API) para rodar.
 > * **Nossa Estrutura:** A API continuará sendo o "motor" que roda os comandos, enquanto a Infrastructure será apenas a "caixa de peças" onde o banco fica configurado.

 ### 2. Movendo o DbContext (A Ponte do Banco)

 O `AppDbContext` é quem conecta no banco. Ele pertence à infraestrutura, não à API.

 1.  **Crie a pasta `Data`** dentro de `src/LivrariaCentral.Infrastructure`.
 2.  **MOVA o arquivo `AppDbContext.cs`** da pasta `Data` da API para a pasta `Data` da Infrastructure.
 3.  **Abra o arquivo movido** e ajuste o namespace na primeira linha:

 ```diff
 - namespace LivrariaCentral.API.Data;
 + namespace LivrariaCentral.Infrastructure.Data;
 ```

 ### 3. Criando a Interface (Contrato no Domain)

 Agora vamos definir o **Contrato**. O Domain diz *o que* precisa ser feito, mas não *como*.

 **1. Crie a pasta `Interfaces` em `src/LivrariaCentral.Domain`.**
 **2. Crie o arquivo `ILivroRepository.cs` e copie o código:**

 ```csharp
 using LivrariaCentral.Domain.Entities;

 namespace LivrariaCentral.Domain.Interfaces;

 public interface ILivroRepository
 {
     // Task<IEnumerable...> -> Devolve uma LISTA de livros (Assíncrono)
     Task<IEnumerable<Livro>> ObterTodosAsync();

     // Task<Livro?> -> Devolve UM livro ou NULO (caso o ID não exista)
     Task<Livro?> ObterPorIdAsync(int id);

     // Task<Livro> -> Devolve o livro cadastrado (com o ID novo gerado)
     Task<Livro> AdicionarAsync(Livro livro);

     // Task -> Apenas faz o trabalho e avisa quando acabou (sem retorno/void)
     Task AtualizarAsync(Livro livro);

     // Task -> Apenas faz o trabalho e avisa quando acabou
     Task RemoverAsync(int id);
 }
 ```

 ### 4. Implementando o Repositório (Mão na Massa na Infra)

 Agora que temos o Contrato (Interface), precisamos do "Funcionário" que vai executar o trabalho usando o Entity Framework.

 **1. Crie a pasta `Repositories` em `src/LivrariaCentral.Infrastructure`.**
 **2. Crie o arquivo `LivroRepository.cs` e copie o código:**

 ```csharp
 using LivrariaCentral.Domain.Entities;
 using LivrariaCentral.Domain.Interfaces;
 using LivrariaCentral.Infrastructure.Data;
 using Microsoft.EntityFrameworkCore;

 namespace LivrariaCentral.Infrastructure.Repositories;

 public class LivroRepository : ILivroRepository
 {
     private readonly AppDbContext _context;

     // Injeção de Dependência: Pedimos a "conexão com o banco" para poder trabalhar
     public LivroRepository(AppDbContext context)
     {
         _context = context;
     }

     public async Task<IEnumerable<Livro>> ObterTodosAsync()
     {
         // Traduz para: SELECT * FROM Livros
         return await _context.Livros.ToListAsync();
     }

     public async Task<Livro?> ObterPorIdAsync(int id)
     {
         // Traduz para: SELECT * FROM Livros WHERE Id = {id} LIMIT 1
         return await _context.Livros.FindAsync(id);
     }

     public async Task<Livro> AdicionarAsync(Livro livro)
     {
         // Prepara o INSERT na memória
         _context.Livros.Add(livro);
         
         // Executa o COMMIT no banco. Só aqui o ID é gerado de verdade.
         await _context.SaveChangesAsync();
         return livro;
     }

     public async Task AtualizarAsync(Livro livro)
     {
         // Avisa o Entity Framework: "Este objeto foi modificado, gere um UPDATE"
         _context.Entry(livro).State = EntityState.Modified;
         await _context.SaveChangesAsync();
     }

     public async Task RemoverAsync(int id)
     {
         // Primeiro precisamos achar o livro para poder excluí-lo
         var livro = await _context.Livros.FindAsync(id);
         if (livro != null)
         {
             // Prepara o DELETE
             _context.Livros.Remove(livro);
             // Executa no banco
             await _context.SaveChangesAsync();
         }
     }
 }
 ```

 ### 5. Configurando a Injeção de Dependência (API)

 Precisamos ensinar a API a usar essas novas classes. O padrão de Injeção de Dependência exige que a gente registre quem é o contrato e quem é o funcionário.

 **Abra o arquivo `Program.cs` na API e faça as alterações:**

 **1. Adicione os `usings` novos no topo:**
 ```csharp
 using LivrariaCentral.Infrastructure.Data; // Onde está o DbContext agora
 using LivrariaCentral.Infrastructure.Repositories; // Implementação (Funcionário)
 using LivrariaCentral.Domain.Interfaces; // Contrato (Vaga)
 // Apague a linha "using LivrariaCentral.API.Data;" se ela ainda estiver lá
 ```

 **2. Registre o Repositório (logo após o AddDbContext):**
 ```csharp
 // ... código anterior de configuração do banco ...
 builder.Services.AddDbContext<AppDbContext>(options =>
     options.UseNpgsql(connectionString));

 // [NOVO] Registrando o Repositório de Livros
 // Isso diz: "Sempre que alguém pedir ILivroRepository, entregue um LivroRepository novo."
 builder.Services.AddScoped<ILivroRepository, LivroRepository>();
 ```

 ### 6. Refatorando a Controller

 Agora vamos limpar a Controller. Ela não deve mais conhecer o banco de dados diretamente. Ela deve conversar apenas com o Repositório.

 **Substitua TODO o conteúdo de:** `src/LivrariaCentral.API/Controllers/LivrosController.cs`

 ```csharp
 using Microsoft.AspNetCore.Mvc;
 using LivrariaCentral.Domain.Entities;
 using LivrariaCentral.Domain.Interfaces; // <--- Agora usamos a Interface do Domain
 using Microsoft.AspNetCore.Authorization;

 namespace LivrariaCentral.API.Controllers;

 [Route("api/[controller]")]
 [ApiController]
 [Authorize]
 public class LivrosController : ControllerBase
 {
     // Não usamos mais o _context aqui! Usamos a Interface do Repositório.
     private readonly ILivroRepository _repository;
     private readonly ILogger<LivrosController> _logger;

     // Injeção de Dependência: O sistema entrega o Repositório pronto para uso
     public LivrosController(ILivroRepository repository, ILogger<LivrosController> logger)
     {
         _repository = repository;
         _logger = logger;
     }

     [HttpGet]
     public async Task<ActionResult<IEnumerable<Livro>>> GetLivros()
     {
         // O Controller pede os dados pro Repositório, sem saber se vem do SQL ou de um arquivo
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
         // Manda o Repositório salvar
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

 Como mudamos o `AppDbContext` de lugar, os outros Controllers vão reclamar. Vamos fazer um curativo rápido para o código compilar.

 **Troque a linha `using LivrariaCentral.API.Data;` por `using LivrariaCentral.Infrastructure.Data;` nos arquivos:**
 * `VendasController.cs`
 * `AuthController.cs`
 * `DashboardController.cs`
 * `RelatoriosController.cs`

 ### 8. Recriando as Migrations (Reset do Banco)

 Como mudamos a estrutura física, precisamos resetar o sistema de migrations.

 **1. Apague a pasta `Migrations` dentro da API.**
 **2. No terminal, crie a nova migration:**

 ```bash
 dotnet ef migrations add RefatoracaoArquitetura --project src/LivrariaCentral.Infrastructure --startup-project src/LivrariaCentral.API
 ```

 > **⚠️ Atenção:** Se aparecer `HostAbortedException`, ignore. Se a última linha for `Done.`, funcionou.

 **3. Resete o banco de dados (Apaga e cria de novo):**

 ```bash
 # Remove o banco antigo (Confirme com 'y' se pedir)
 dotnet ef database drop --project src/LivrariaCentral.Infrastructure --startup-project src/LivrariaCentral.API --force

 # Cria o novo banco
 dotnet ef database update --project src/LivrariaCentral.Infrastructure --startup-project src/LivrariaCentral.API
 ```

 **✅ Checkpoint:** Rode a API (`dotnet run`). Ela deve iniciar sem erros vermelhos. (Lembre-se de recriar seu usuário admin pelo Swagger, pois o banco foi zerado!).

  ## 🚀 Sessão 4: Camada de Aplicação (Services e Regras de Negócio)

 O objetivo agora é tirar a inteligência do Controller e passá-la para um Serviço. O Controller deve ser apenas um "recepcionista" (recebe o pedido e devolve a resposta). Quem trabalha é o **Service**.

 > **🧠 Conceito: Orquestração**
 > O `VendaService` é como um maestro. Ele não toca os instrumentos (não acessa o banco diretamente). Ele comanda os músicos (`LivroRepository` e `VendaRepository`) para que toquem juntos na hora certa.

 

 ### 1. Criando o Repositório de Vendas

 O Service vai precisar salvar a venda no banco. Como estamos usando Repositórios, precisamos criar um para a tabela `Vendas` também.

 **A. Crie a Interface no Domain:**

 **1. Crie o arquivo `IVendaRepository.cs` em `src/LivrariaCentral.Domain/Interfaces`:**

 ```csharp
 using LivrariaCentral.Domain.Entities;

 namespace LivrariaCentral.Domain.Interfaces;

 public interface IVendaRepository
 {
     Task AdicionarAsync(Venda venda);
 }
 ```

 **B. Crie a Implementação na Infra:**

 **1. Crie o arquivo `VendaRepository.cs` em `src/LivrariaCentral.Infrastructure/Repositories`:**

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

 **1. Crie a pasta `Interfaces` dentro de `src/LivrariaCentral.Application`.**
 **2. Crie o arquivo `IVendaService.cs`:**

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

 **1. Crie a pasta `Services` dentro de `src/LivrariaCentral.Application`.**
 **2. Crie o arquivo `VendaService.cs`:**

 ```csharp
 using LivrariaCentral.Application.Interfaces;
 using LivrariaCentral.Domain.Entities;
 using LivrariaCentral.Domain.Interfaces;

 namespace LivrariaCentral.Application.Services;

 public class VendaService : IVendaService
 {
     private readonly ILivroRepository _livroRepository;
     private readonly IVendaRepository _vendaRepository;

     // O Service pede os repositórios que precisa para trabalhar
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

 Precisamos avisar a API que essas novas classes existem e como criá-las.

 **Abra o arquivo `Program.cs` na API e faça as alterações:**

 **1. Adicione os Usings:**
 ```csharp
 using LivrariaCentral.Application.Interfaces;
 using LivrariaCentral.Application.Services;
 ```

 **2. Atualize o bloco de serviços (logo após o ILivroRepository):**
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

 **Substitua o conteúdo de `src/LivrariaCentral.API/Controllers/VendasController.cs`:**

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

     // NOTA: O método GetVendas (Histórico) está quebrado temporariamente.
     // Vamos corrigi-lo na próxima sessão. Se ele impedir a compilação, comente-o por enquanto.
 }
 ```

 ## 🚀 Sessão 5: DTOs e AutoMapper (Protegendo os Dados)

 Atualmente, nossa API retorna as classes `Livro` e `Venda` diretamente do banco de dados. Isso é ruim porque expõe a estrutura interna e dificulta a evolução do sistema.

 Vamos criar objetos específicos para transporte de dados (**DTOs**) e usar o **AutoMapper** para converter automaticamente de `Entidade` -> `DTO`.

 > **🧠 Conceito: DTO vs Entidade**
 > * **Entidade (Domain):** Tem regras de negócio e mapeia para o banco (`DataCadastro`, `SenhaHash`).
 > * **DTO (Application):** É uma "casca" burra, usada apenas para enviar dados para a tela (`Titulo`, `Preco`).

 ### 1. Instalando o AutoMapper

 Precisamos de duas bibliotecas: uma no Core (Application) para definir os mapas, e uma na API para injeção de dependência.

 **Rode no terminal (na raiz da solução):**

 ```bash
 # 1. Instala AutoMapper v12 no Application (Onde ficam os Profiles)
 dotnet add src/LivrariaCentral.Application/LivrariaCentral.Application.csproj package AutoMapper --version 12.0.1

 # 2. Instala a Extensão v12 na API (Isso já puxa o AutoMapper v12 automaticamente para a API)
 dotnet add src/LivrariaCentral.API/LivrariaCentral.API.csproj package AutoMapper.Extensions.Microsoft.DependencyInjection --version 12.0.1
 ```

 ### 2. Criando os DTOs (Application)

 Vamos criar as classes que definem o que o usuário **vê** e o que o usuário **envia**.

 **1. Crie a pasta `DTOs` dentro de `src/LivrariaCentral.Application`.**
 **2. Crie os arquivos abaixo:**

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

 Primeiro precisamos alterar a entidade Venda para incluir a navegação.

 **Abra o arquivo `Venda.cs` na pasta `Entities` em `LivrariaCentral.Domain` e atualize:**

 ```csharp
 namespace LivrariaCentral.Domain.Entities;

 public class Venda
 {
     public int Id { get; set; }
     public int LivroId { get; set; }
     // [NOVO] Propriedade de Navegação (Permite acessar venda.Livro.Titulo)
     public Livro? Livro { get; set; }
     public int Quantidade { get; set; }
     public decimal ValorTotal { get; set; }
     public DateTime DataVenda { get; set; } = DateTime.UtcNow;
 }
 ```

 Agora vamos ensinar o AutoMapper a converter `Livro` em `LivroDTO` e vice-versa.

 **1. Crie a pasta `Mappings` dentro de `src/LivrariaCentral.Application`.**
 **2. Crie o arquivo `MappingProfile.cs` e copie o código:**

 ```csharp
 using AutoMapper;
 using LivrariaCentral.Application.DTOs;
 using LivrariaCentral.Domain.Entities;

 namespace LivrariaCentral.Application.Mappings;

 public class MappingProfile : Profile
 {
     public MappingProfile()
     {
         // Livro -> LivroDTO (Saída) e vice-versa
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

 **Abra o arquivo `Program.cs` na API e adicione antes do `var app = builder.Build();`:**

 ```csharp
 // ... outros builders ...

 // Adiciona o AutoMapper (Ele escaneia a camada de Application procurando perfis)
 builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

 var app = builder.Build();
 ```

 ### 5. Refatorando LivrosController (Usando DTOs)

 Agora vamos mudar a Controller para nunca mais ver a Entidade `Livro` diretamente.

 **Substitua TODO o conteúdo de `LivrosController.cs`:**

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
     private readonly IMapper _mapper; // <--- O tradutor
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
         
         // Mapeia as alterações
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

 **A. Atualize a Interface `IVendaRepository` (Domain):**
 Adicione:
 ```csharp
 Task<IEnumerable<Venda>> ObterTodasComLivrosAsync();
 ```

 **B. Atualize o Repositório `VendaRepository` (Infra):**
 Adicione o `using Microsoft.EntityFrameworkCore;` no topo e implemente:
 ```csharp
 public async Task<IEnumerable<Venda>> ObterTodasComLivrosAsync()
 {
     // O "Include" faz o JOIN automático com a tabela de Livros
     return await _context.Vendas
         .Include(v => v.Livro) 
         .OrderByDescending(v => v.DataVenda)
         .ToListAsync();
 }
 ```

 **C. Atualize o Service `IVendaService` e `VendaService` (Application):**
 **Interface:** `Task<IEnumerable<Venda>> ObterHistoricoAsync();`
 **Service:** `public async Task<IEnumerable<Venda>> ObterHistoricoAsync() => await _vendaRepository.ObterTodasComLivrosAsync();`

 **D. Atualize o `VendasController` (API):**
 Substitua TODO o conteúdo pelo código abaixo. Observe o método `GetVendas` no final.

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
             var vendaRealizada = await _vendaService.RealizarVendaAsync(novaVenda.LivroId, novaVenda.Quantidade);
             _logger.LogInformation("Venda realizada com sucesso: ID {Id}", vendaRealizada.Id);
             return Ok(new { mensagem = "Venda realizada com sucesso!" });
         }
         catch (Exception ex)
         {
             _logger.LogWarning(ex.Message);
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
 }
 ```

 ## 🚀 Sessão 6: Validações Avançadas (FluentValidation)

 Atualmente, nossas regras de validação (como "Título obrigatório") estão "sujando" os arquivos de DTO com anotações (`[Required]`). Se a regra mudar, temos que mexer no DTO. Vamos separar isso usando o padrão **FluentValidation**.

 > **🧠 Conceito: Separação de Responsabilidades**
 > * **DTO:** Só carrega dados.
 > * **Validator:** Só contém regras (se é obrigatório, tamanho máximo, etc).

 ### 1. Instalando os Pacotes

 Precisamos de dois pacotes: um no Core (Application) para criar as regras e outro na API para integrá-las automaticamente.

 **Rode no terminal (na raiz da solução):**

 ```bash
 # Instala a biblioteca de validação no Application
 dotnet add src/LivrariaCentral.Application/LivrariaCentral.Application.csproj package FluentValidation

 # Instala a integração automática para a API
 dotnet add src/LivrariaCentral.API/LivrariaCentral.API.csproj package FluentValidation.AspNetCore
 ```

 ### 2. Criando o DTO de Venda (Correção)

 Percebemos que na sessão anterior o `VendasController` ainda estava recebendo a Entidade `Venda` direto. Vamos criar um DTO para cadastro de venda.

 **Crie o arquivo `VendaCreateDTO.cs` em `src/LivrariaCentral.Application/DTOs`:**

 ```csharp
 namespace LivrariaCentral.Application.DTOs;

 public class VendaCreateDTO
 {
     public int LivroId { get; set; }
     public int Quantidade { get; set; }
 }
 ```

 ### 3. Criando os Validadores (Application)

 Vamos criar uma pasta para guardar as regras. Assim, o DTO fica limpo e o Validator centraliza a lógica.

 **1. Crie a pasta `Validators` dentro de `src/LivrariaCentral.Application`.**
 **2. Crie o arquivo `LivroCreateValidator.cs`:**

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

 **3. Crie o arquivo `VendaCreateValidator.cs`:**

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

 ### 4. Limpando os DTOs

 Agora podemos remover as anotações antigas (`[Required]`, `[Range]`) do `LivroCreateDTO`.

 **Abra `src/LivrariaCentral.Application/DTOs/LivroCreateDTO.cs` e substitua por:**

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

 Precisamos configurar a API para usar o FluentValidation automaticamente.

 **Abra o arquivo `Program.cs` na API e faça as alterações:**

 **1. Adicione os Usings:**
 ```csharp
 using FluentValidation;
 using FluentValidation.AspNetCore;
 using LivrariaCentral.Application.Validators; // Para achar os validadores
 ```

 **2. Registre os validadores (logo após o AddAutoMapper):**
 ```csharp
 // ... AddAutoMapper ...

 // [NOVO] Configuração do FluentValidation
 builder.Services.AddFluentValidationAutoValidation(); // Habilita validação automática
 builder.Services.AddValidatorsFromAssemblyContaining<LivroCreateValidator>(); // Registra todos os validadores da pasta

 var app = builder.Build();
 ```

 ### 6. Atualizando o VendasController

 Como criamos o `VendaCreateDTO`, precisamos atualizar o Controller para aceitá-lo em vez da Entidade `Venda`.

 **Abra `src/LivrariaCentral.API/Controllers/VendasController.cs` e altere o método `RealizarVenda`:**

 ```csharp
     [HttpPost]
     // Agora recebe o DTO limpo, que já foi validado pelo FluentValidation antes de chegar aqui
     public async Task<IActionResult> RealizarVenda(VendaCreateDTO vendaDto) 
     {
         try
         {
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

 ## 🚀 Sessão 7: Tratamento Global de Erros (Middleware)

 O objetivo hoje é centralizar o tratamento de exceções.

 > **🧠 Conceito: Middleware**
 > Imagine um porteiro que intercepta **todas** as requisições que entram e saem da API. Se acontecer um erro em qualquer lugar do sistema, esse porteiro captura o erro, formata uma mensagem bonita (JSON) e devolve para o usuário, sem que o sistema quebre feio.

 

 ### 1. Criando a Exceção Personalizada (Domain)

 Primeiro, precisamos diferenciar um "erro planejado" (ex: estoque baixo) de um "erro acidental" (ex: bug no código ou banco fora do ar).

 **1. Crie a pasta `Exceptions` em `src/LivrariaCentral.Domain`.**
 **2. Crie o arquivo `RegraNegocioException.cs`:**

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

 Agora vamos usar essa exceção no nosso serviço de vendas. Em vez de lançar um erro genérico (`Exception`), lançaremos nosso erro específico.

 **Abra o arquivo `src/LivrariaCentral.Application/Services/VendaService.cs`:**

 1. Adicione o using: `using LivrariaCentral.Domain.Exceptions;`
 2. Troque os `throw new Exception` por `throw new RegraNegocioException`.

 ```csharp
 // ...
 if (livro == null) 
      throw new RegraNegocioException("Livro não encontrado.");

 if (livro.Estoque < quantidade)
      throw new RegraNegocioException($"Estoque insuficiente. Restam apenas {livro.Estoque}.");
 // ...
 ```

 ### 3. Criando o Middleware (API)

 Aqui acontece a mágica. Vamos criar a classe que intercepta **todas** as requisições.

 **1. Crie a pasta `Middlewares` em `src/LivrariaCentral.API`.**
 **2. Crie o arquivo `ErrorMiddleware.cs`:**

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
             // Se der erro em qualquer lugar, captura e trata aqui
             await HandleExceptionAsync(context, ex);
         }
     }

     private Task HandleExceptionAsync(HttpContext context, Exception exception)
     {
         context.Response.ContentType = "application/json";

         // Padrão: Erro 500 (Interno - Algo quebrou de verdade)
         var code = HttpStatusCode.InternalServerError;
         var message = "Ocorreu um erro interno no servidor.";

         // Se for nossa exceção de negócio, muda para 400 (Bad Request - Erro do usuário)
         if (exception is RegraNegocioException)
         {
             code = HttpStatusCode.BadRequest;
             message = exception.Message;
         }
         else
         {
             // Se for erro grave (bug), loga para o desenvolvedor ver no console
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

 **Abra o arquivo `Program.cs` na API:**

 1. Adicione: `using LivrariaCentral.API.Middlewares;`
 2. Adicione a linha `app.UseMiddleware<ErrorMiddleware>();` **ANTES** dos controllers e da autenticação. A ordem importa muito!

 ```csharp
 var app = builder.Build();

 // --- ADICIONE AQUI ---
 // Isso garante que o tratamento de erros envolva toda a aplicação
 app.UseMiddleware<ErrorMiddleware>();
 // ---------------------

 if (app.Environment.IsDevelopment())
 {
 // ...
 ```

 ### 5. Limpando os Controllers (Refatoração Final)

 Agora podemos remover o `try-catch` repetitivo dos controllers. Se o Service lançar erro, o Middleware pega automaticamente.

 **Abra o arquivo `src/LivrariaCentral.API/Controllers/VendasController.cs` e limpe o método `RealizarVenda`:**

 ```csharp
     [HttpPost]
     public async Task<IActionResult> RealizarVenda(VendaCreateDTO vendaDto)
     {
         // Olha como ficou limpo! Sem try-catch.
         // 1. Se der erro de validação (FluentValidation), nem chega aqui.
         // 2. Se der erro de regra (Estoque), o Service joga a exceção e o Middleware trata.
         
         var vendaRealizada = await _vendaService.RealizarVendaAsync(vendaDto.LivroId, vendaDto.Quantidade);

         _logger.LogInformation("Venda realizada com sucesso: ID {Id}", vendaRealizada.Id);

         return Ok(new { mensagem = "Venda realizada com sucesso!" });
     }
 ```

 ## 🚀 Sessão 8: Testes Unitários (xUnit + Moq)

 Vamos criar um projeto separado apenas para testes. Ele vai simular situações (Cenários) e verificar se o `VendaService` reage como esperado, sem precisar rodar o banco de verdade.

 > **🧠 Conceito: Mock (Dublê)**
 > Como vamos testar a Venda sem acessar o Banco?
 > Criamos um **Mock** (um objeto falso) do Repositório. Nós dizemos a ele: "Quando alguém pedir o livro 1, finja que devolveu este objeto aqui". Assim, testamos a lógica do Service isoladamente.

 ### 1. Criando o Projeto de Testes

 Vamos usar o **xUnit**, padrão de mercado no .NET.

 **Rode no terminal (na raiz da solução):**

 ```bash
 # 1. Cria o projeto de testes
 dotnet new xunit -n LivrariaCentral.Tests -o src/LivrariaCentral.Tests

 # 2. Adiciona à solução
 dotnet sln add src/LivrariaCentral.Tests/LivrariaCentral.Tests.csproj
 ```

 ### 2. Configurando Referências e Pacotes

 O projeto de testes precisa enxergar o `Domain` e o `Application`. Também precisamos do **Moq** para criar os dublês.

 ```bash
 # Referências do Projeto
 dotnet add src/LivrariaCentral.Tests/LivrariaCentral.Tests.csproj reference src/LivrariaCentral.Application/LivrariaCentral.Application.csproj
 dotnet add src/LivrariaCentral.Tests/LivrariaCentral.Tests.csproj reference src/LivrariaCentral.Domain/LivrariaCentral.Domain.csproj

 # Instala o Moq (Mocking Framework)
 dotnet add src/LivrariaCentral.Tests/LivrariaCentral.Tests.csproj package Moq
 ```

 ### 3. Criando o Teste do VendaService

 Vamos testar 3 cenários fundamentais:
 1.  **Erro:** Tentar comprar um livro inexistente.
 2.  **Erro:** Tentar comprar mais do que o estoque.
 3.  **Sucesso:** Compra válida (deve baixar estoque e salvar).

 **1. Apague o arquivo `UnitTest1.cs` da pasta `src/LivrariaCentral.Tests`.**
 **2. Crie a pasta `Services`.**
 **3. Crie o arquivo `VendaServiceTests.cs` e copie:**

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

         // Injeta os Mocks no Service (Engana o service com nossos dublês)
         _service = new VendaService(_livroRepoMock.Object, _vendaRepoMock.Object);
     }

     [Fact] // Indica que é um teste unitário simples
     public async Task RealizarVenda_LivroInexistente_DeveLancarException()
     {
         // ARRANGE (Preparação)
         // Configura o Mock para retornar NULL quando buscar qualquer ID
         _livroRepoMock.Setup(repo => repo.ObterPorIdAsync(It.IsAny<int>()))
             .ReturnsAsync((Livro?)null);

         // ACT & ASSERT (Ação e Verificação)
         // Espera que o serviço lance RegraNegocioException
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

 **Rode no terminal:**

 ```bash
 dotnet test
 ```

 ### 5. O Resultado Esperado

 Você deve ver algo assim (verde):

 ```text
 Aprovado!  - Falha:     0, Aprovado:     3, Ignorado:     0, Total:     3
 ```

 **Parabéns!** 🎉 Você completou a **Fase 2** com honra.

 **O que você construiu:**
 1.  Arquitetura Limpa (Domain, App, Infra, API).
 2.  Repositórios desacoplados.
 3.  Services com Regra de Negócio pura.
 4.  DTOs e AutoMapper para proteção de dados.
 5.  Validação Automática (FluentValidation).
 6.  Tratamento de Erros Global (Middleware).
 7.  Testes Unitários Automatizados.

 Você acabou de transformar um projetinho simples em um **Software Enterprise**. 🚀
