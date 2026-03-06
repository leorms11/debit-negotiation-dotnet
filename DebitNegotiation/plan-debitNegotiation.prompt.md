# Plan: Implementação da API REST de Negociação de Débitos

## TL;DR
Implementar uma API REST completa em ASP.NET Core 10 projetada para consumo por um Bot Agent (IA), com foco em respostas estruturadas, endpoints previsíveis, tratamento de erros robusto e schemas bem definidos. Necessário: banco de dados, modelos de domínio, persistência, endpoints REST determinísticos e validações. A API deve ser agnóstica a clientes humanos e otimizada para processamento automatizado.

## Objetivos Principais
1. Fornecer uma API REST de consulta de débitos **consumível por Bot Agent**
2. Permitir que um Bot Agent acesse e processe informações detalhadas sobre negociações de débitos
3. Acompanhar o progresso das negociações em tempo real com respostas estruturadas
4. Permitir que o Bot Agent cadastre usuários e gerencie débitos de forma automatizada
5. Garantir respostas determinísticas e previsíveis para processamento por IA
6. Facilitar integração com LLMs (Large Language Models) através de schemas bem definidos

## Steps

### 1. Configurar Infraestrutura de Persistência
- Adicionar Entity Framework Core ao projeto
- Configurar DbContext para gerenciar entidades
- Definir string de conexão do banco de dados (appsettings.json)
- Criar e aplicar migrations iniciais para User e Debit
- Escolher provedor de banco de dados (SQL Server/PostgreSQL/SQLite)

### 2. Criar Modelos de Domínio
- Implementar entidade `User` com propriedades básicas (Id, Name, Email, CPF/CNPJ, etc)
- Implementar entidade `Debit` com detalhes (Id, UserId, Amount, DueDate, Status, etc)
- Implementar entidade `NegotiationSession` para rastrear negociações (Id, DebitId, StartDate, Status, etc)
- Definir relacionamentos (One-to-Many entre User e Debit, One-to-Many entre Debit e NegotiationSession)
- Adicionar validações básicas (Required, Length, Range, etc)

### 3. Implementar Repositórios e Serviços
- Criar interface `IRepository<T>` genérica
- Implementar `UserRepository` e `DebitRepository`
- Criar serviço `UserService` para lógica de negócio de usuários
- Criar serviço `DebitService` para lógica de negócio de débitos
- Criar serviço `NegotiationService` para gerenciar negociações
- Registrar serviços e repositórios no DI container (Program.cs)

### 4. Desenvolver Endpoints REST
- **User Endpoints:**
  - POST /api/users - Cadastrar novo usuário
  - GET /api/users/{id} - Obter dados de um usuário
  - GET /api/users/{id}/debits - Listar débitos de um usuário
  - PUT /api/users/{id} - Atualizar dados do usuário

- **Debit Endpoints:**
  - POST /api/debits - Cadastrar novo débito
  - GET /api/debits/{id} - Obter detalhes de um débito
  - GET /api/users/{userId}/debits - Listar débitos por usuário
  - PUT /api/debits/{id} - Atualizar débito

- **Negotiation Endpoints:**
  - POST /api/debits/{debitId}/negotiations - Iniciar negociação
  - GET /api/debits/{debitId}/negotiations - Consultar negociações
  - GET /api/negotiations/{negotiationId} - Obter status da negociação
  - PUT /api/negotiations/{negotiationId} - Atualizar status da negociação

### 5. Adicionar Validações e Tratamento de Erros
- Criar DTOs (Data Transfer Objects) para requisições e respostas
- Implementar validações com FluentValidation ou DataAnnotations
- Criar middleware centralizado para tratamento de exceções
- Implementar respostas padronizadas de erro (status codes, mensagens)
- Adicionar logging de requisições e erros

### 6. Documentar API com OpenAPI/Swagger
- Configurar geração de documentação OpenAPI (já há suporte)
- Adicionar anotações Swagger aos endpoints
- Mapear endpoint GET /swagger para interface interativa
- Documentar modelos de request/response

## Considerações Para Bot Agent (IA)

### 1. Respostas Estruturadas e Determinísticas
- **JSON Schema bem definido:** Todos os endpoints devem retornar schemas JSON consistentes e bem documentados
- **Tipagem forte:** Cada campo deve ter tipo explícito (string, number, boolean, object, array)
- **Campos obrigatórios:** Indicar quais campos são sempre presentes vs. opcionais
- **Enums para status:** Usar enumerações para status de débito, negociação, etc. (ex: "PENDING", "APPROVED", "REJECTED")
- **Timestamps ISO 8601:** Datas/horas em formato padrão (ex: 2026-03-05T10:30:00Z)

### 2. Endpoints Previsíveis e RESTful
- **Convenções claras:** Seguir padrão REST estritamente (GET para leitura, POST para criação, PUT para update, DELETE para remoção)
- **Caminhos intuitivos:** Recursos aninhados claros (ex: `/api/users/{userId}/debits/{debitId}`)
- **Query parameters padronizados:** Filtros, ordenação, paginação com nomes consistentes
- **Versionamento de API:** Considerar `/api/v1/` para permitir mudanças futuras sem quebrar bots existentes

### 3. Tratamento de Erros Robusto
- **HTTP Status codes consistentes:** 200 (OK), 201 (Created), 400 (Bad Request), 404 (Not Found), 500 (Server Error)
- **Erro estruturado:** Sempre retornar objeto com `code`, `message`, e `details`
- **Retry-friendly:** Indicar se o erro é transitório (429 - Too Many Requests) ou permanente (400 - Bad Request)
- **Rastreamento de erros:** Incluir `traceId` em respostas de erro para debugging

### 4. Documentação para Consumo por IA
- **OpenAPI 3.0+:** Documentação completa em `/api/openapi.json` ou `/api/swagger/v1/swagger.json`
- **Descrições detalhadas:** Cada endpoint e modelo deve ter descrição clara em português/inglês
- **Exemplos de request/response:** Valores de exemplo para que o Bot Agent entenda o uso
- **Constraints documentadas:** Limites, regras de negócio, validações esperadas
- **Webhooks ou polling:** Documentar como o Bot pode acompanhar atualizações (polling com última_atualizacao)

### 5. Performance e Escalabilidade
- **Paginação obrigatória:** Limitar respostas em listas para evitar timeouts
- **Caching de dados:** Headers ETag e Cache-Control para respostas que não mudam frequentemente
- **Rate limiting claro:** Documentar limites de requisições (ex: 100 req/min) com headers informativos
- **Operações assíncronas:** Para operações longas, usar padrão de polling com status URL

### 6. Segurança para Bots
- **API Key ou Bearer Token:** Identificar e rastrear qual Bot Agent está consumindo a API
- **CORS configurado:** Permitir requisições de servidores do Bot Agent
- **HTTPS obrigatório:** Todas as comunicações devem ser criptografadas
- **Audit logging:** Registrar todas as ações realizadas pelo Bot para conformidade

## Mudanças no Plano de Implementação

### Prioridade Aumentada
- **Altíssima:** Schema OpenAPI bem documentado (necessário para Bot Agent entender a API)
- **Altíssima:** Respostas com tipos estruturados e campos previsíveis
- **Alta:** Tratamento de erros com estrutura consistente

### Novos Steps Adicionados
- **Step 6a: Implementar Error Handling Centralizado** com respostas estruturadas para IA
- **Step 6b: Documentar OpenAPI com exemplos** específicos para consumo por Bot
- **Step 7: Implementar Rate Limiting e Logging** para monitorar uso do Bot

### Alterações nos Endpoints
- Adicionar header `X-Request-ID` a todas as respostas para traceamento
- Incluir `meta` object em respostas com `timestamp`, `version`, `trace_id`
- Retornar sempre um objeto wrapper com `data`, `error`, e `meta`

Exemplo de resposta padrão:
```json
{
  "data": {
    "id": "user-123",
    "name": "João Silva",
    "email": "joao@example.com",
    "debits": [...]
  },
  "error": null,
  "meta": {
    "timestamp": "2026-03-05T10:30:00Z",
    "version": "1.0",
    "trace_id": "abc-123-def"
  }
}
```

## Princípios de Clean Architecture e Clean Code

### Clean Architecture - Estrutura de Camadas
1. **Domain Layer (Entities & Interfaces)**
   - Entidades de domínio (User, Debit, NegotiationSession)
   - Interfaces de repositórios (IUserRepository, IDebitRepository)
   - Interfaces de serviços (IUserService, IDebitService)
   - Nenhuma dependência externa

2. **Application Layer (Use Cases & Services)**
   - Serviços implementando lógica de negócio
   - DTOs para entrada/saída de dados
   - Validadores (FluentValidation)
   - Mapeadores (AutoMapper)
   - Nenhuma dependência de Infrastructure ou Presentation

3. **Infrastructure Layer (Data & External Services)**
   - DbContext do Entity Framework Core
   - Implementação de repositórios
   - Migrations do banco de dados
   - Configurações de conexão

4. **Presentation Layer (Controllers & Middleware)**
   - Controllers REST
   - Middleware de error handling
   - Middleware de logging
   - Configuração de rotas e OpenAPI

### Clean Code Principles
- **Single Responsibility Principle (SRP):** Cada classe tem uma única razão para mudar
- **Nomes significativos:** Variáveis, funções e classes com nomes claros e descritivos
- **Funções pequenas:** Métodos com responsabilidade única
- **Sem "magic numbers":** Usar constantes nomeadas
- **Sem duplicação:** DRY (Don't Repeat Yourself)
- **Tratamento de erros adequado:** Custom exceptions e mensagens claras
- **Comments apenas para o "porquê":** Código legível dispensa comentários óbvios
- **Testes unitários:** Código testável desde o início

## Estrutura de Pastas Proposta (Clean Architecture)
- **Decisão CONFIRMADA:** SQL Server
- Foco exclusivo em desenvolvimento, sem preocupações com produção
- Utilizar LocalDB ou SQL Server Express para testes locais
- Migrations com Entity Framework Core para versionamento do schema

### 2. Autenticação e Autorização ✅
- **Decisão CONFIRMADA:** SEM autenticação
- SEM controle de acesso por papel
- Endpoints públicos para consumo por Bot Agent
- Focar em validação de dados de entrada, não em segurança de acesso

### 3. Estrutura do Projeto ✅
- **Decisão CONFIRMADA:** Arquitetura MONOLÍTICA
- Usar padrão **Clean Architecture** para organização de camadas
- Manter tudo em um único projeto (DebitNegotiation)
- Aplicar **Clean Code** principles em todo o código
- Separação clara de camadas dentro do projeto

### 4. Melhorias Futuras
- Implementar paginação nas listagens
- Adicionar filtros avançados para débitos e negociações
- Implementar notificações em tempo real (SignalR)
- Adicionar relatórios de negociações
- Implementar testes unitários e de integração

## Estrutura de Pastas Proposta (Clean Architecture)

```
DebitNegotiation/
│
├── Domain/                          # 🔵 Domain Layer
│   ├── Entities/
│   │   ├── User.cs
│   │   ├── Debit.cs
│   │   └── NegotiationSession.cs
│   ├── Enums/
│   │   ├── DebitStatus.cs
│   │   └── NegotiationStatus.cs
│   └── Interfaces/
│       ├── Repositories/
│       │   ├── IUserRepository.cs
│       │   ├── IDebitRepository.cs
│       │   └── INegotiationRepository.cs
│       └── Services/
│           ├── IUserService.cs
│           ├── IDebitService.cs
│           └── INegotiationService.cs
│
├── Application/                     # 🟢 Application Layer
│   ├── DTOs/
│   │   ├── User/
│   │   │   ├── CreateUserDto.cs
│   │   │   ├── GetUserDto.cs
│   │   │   └── UpdateUserDto.cs
│   │   ├── Debit/
│   │   │   ├── CreateDebitDto.cs
│   │   │   ├── GetDebitDto.cs
│   │   │   └── UpdateDebitDto.cs
│   │   └── Negotiation/
│   │       ├── CreateNegotiationDto.cs
│   │       └── GetNegotiationDto.cs
│   ├── Services/
│   │   ├── UserService.cs
│   │   ├── DebitService.cs
│   │   └── NegotiationService.cs
│   ├── Validators/
│   │   ├── CreateUserValidator.cs
│   │   ├── CreateDebitValidator.cs
│   │   └── CreateNegotiationValidator.cs
│   └── Mappers/
│       ├── UserMappingProfile.cs
│       ├── DebitMappingProfile.cs
│       └── NegotiationMappingProfile.cs
│
├── Infrastructure/                  # 🟡 Infrastructure Layer
│   ├── Data/
│   │   ├── DebitNegotiationDbContext.cs
│   │   └── Migrations/
│   │       └── [Migrations EF Core]
│   └── Repositories/
│       ├── UserRepository.cs
│       ├── DebitRepository.cs
│       └── NegotiationRepository.cs
│
├── Presentation/                    # 🟠 Presentation Layer
│   ├── Controllers/
│   │   ├── UsersController.cs
│   │   ├── DebitsController.cs
│   │   └── NegotiationsController.cs
│   ├── Middleware/
│   │   ├── ErrorHandlingMiddleware.cs
│   │   └── LoggingMiddleware.cs
│   ├── Extensions/
│   │   └── ServiceCollectionExtensions.cs
│   └── Responses/
│       ├── ApiResponse.cs
│       ├── ApiErrorResponse.cs
│       └── ApiMetadata.cs
│
├── Common/                          # 🔘 Shared/Common
│   ├── Exceptions/
│   │   ├── ApiException.cs
│   │   ├── EntityNotFoundException.cs
│   │   └── ValidationException.cs
│   ├── Constants/
│   │   └── ApiConstants.cs
│   └── Extensions/
│       └── StringExtensions.cs
│
├── Program.cs
├── appsettings.json
├── appsettings.Development.json
└── DebitNegotiation.csproj
```

## Prioridades (Revisadas para Bot Agent + Clean Architecture)

1. **Altíssima:** Estruturar projeto com Clean Architecture (pastas e camadas)
2. **Altíssima:** Schema OpenAPI 3.0+ bem documentado com exemplos
3. **Altíssima:** Criar modelo de resposta padrão (wrapper com data/error/meta)
4. **Alta:** Modelos de domínio + Enums + Interfaces (Domain Layer)
5. **Alta:** Entity Framework Core + DbContext + Migrations (SQL Server)
6. **Alta:** Implementar repositórios base e padrão genérico (Infrastructure Layer)
7. **Alta:** DTOs e Validadores (Application Layer)
8. **Alta:** Error handling centralizado com estrutura consistente
9. **Alta:** Endpoints básicos de CRUD (User, Debit) com tipos explícitos (Presentation Layer)
10. **Média:** Endpoints de negociação com status enumerados
11. **Média:** Rate limiting e logging de requisições
12. **Média:** Documentação Swagger interativa
13. **Baixa:** Melhorias futuras (webhooks, cache avançado, testes, etc)

