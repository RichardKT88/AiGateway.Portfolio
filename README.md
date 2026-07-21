# AiGateway.Portfolio

> Web API .NET 10 que consome diferentes provedores de IA (OpenAI, Anthropic) de forma agnóstica, usando Strategy Pattern.

## Sobre o projeto

API que expõe um único endpoint de chat capaz de rotear a requisição para diferentes provedores de IA — sem que o consumidor da API precise conhecer os detalhes de cada integração. O projeto foi construído como peça de portfólio para demonstrar a aplicação prática do Strategy Pattern em um cenário real: múltiplas implementações de um mesmo contrato, selecionadas em tempo de execução.

## Arquitetura e decisões técnicas

- **Strategy Pattern:** `IAiChatProvider` define o contrato único de "completar um chat"; cada provedor de IA (`OpenAiChatProvider`, `AnthropicChatProvider`) é uma estratégia concreta, sem que nenhuma delas conheça a existência da outra
- **Seleção em runtime:** `AiChatProviderFactory` resolve a estratégia correta pelo nome do provedor recebido na requisição, sem `if/else` ou `switch` espalhado pela aplicação
- **Extensibilidade:** adicionar um novo provedor (ex: Azure OpenAI, Gemini) significa criar uma nova classe e registrá-la no DI — nenhuma linha de código existente precisa mudar
- **Trade-off consciente:** a camada de Application referencia diretamente a interface `IAiChatProviderFactory` definida na Infrastructure, o que é uma pequena quebra da regra estrita de Clean Architecture (Application não deveria depender de Infrastructure). Em uma versão mais rigorosa, essa interface moveria para o Domain ou Application, deixando só a implementação na Infrastructure

```mermaid
flowchart LR
    A[POST /api/chat/provider] --> B[CompleteChatUseCase]
    B --> C[AiChatProviderFactory]
    C -->|resolve por nome| D[OpenAiChatProvider]
    C -->|resolve por nome| E[AnthropicChatProvider]
    D --> F[API OpenAI]
    E --> G[API Anthropic]
```

## Tecnologias utilizadas

- .NET 10
- ASP.NET Core Minimal APIs
- HttpClientFactory
- xUnit + FluentAssertions + NSubstitute

## Como rodar o projeto

Pré-requisitos:
- .NET 10 SDK

```bash
# clonar o repositório
git clone https://github.com/RichardKT88/AiGateway.Portfolio.git
cd AiGateway.Portfolio

# restaurar dependências
dotnet restore

# configurar as chaves de API (appsettings.Development.json ou variáveis de ambiente)
# AiProviders:OpenAI:ApiKey
# AiProviders:Anthropic:ApiKey

# rodar a API
dotnet run --project src/AiGateway.Api
```

A API estará disponível em `https://localhost:5001` (Swagger em `/swagger`).

### Testando o fluxo

```bash
curl -X POST https://localhost:5001/api/chat/openai \
  -H "Content-Type: application/json" \
  -d '{"prompt": "Explique CQRS em uma frase"}'

curl -X POST https://localhost:5001/api/chat/anthropic \
  -H "Content-Type: application/json" \
  -d '{"prompt": "Explique CQRS em uma frase"}'
```

Mesmo body, mesmo endpoint — só o parâmetro de rota muda o provedor usado.

## Estrutura do projeto

```
src/
  AiGateway.Domain/           # contrato IAiChatProvider, modelos de request/response
  AiGateway.Application/      # caso de uso (CompleteChatUseCase)
  AiGateway.Infrastructure/   # implementações concretas por provedor, factory de seleção
  AiGateway.Api/               # endpoints REST (minimal API)
tests/
  AiGateway.UnitTests/         # seleção de estratégia e caso de uso, com providers fake
```

## Testes

```bash
dotnet test tests/AiGateway.UnitTests
```

Os testes cobrem a lógica de seleção de estratégia (`AiChatProviderFactory`) e a orquestração do caso de uso, usando um `IAiChatProvider` fake — sem chamar as APIs de IA reais, evitando custo e flakiness em testes.

## Status do projeto

- Em desenvolvimento — projeto de portfólio

## Aprendizados

Esse projeto foi minha forma de aplicar o Strategy Pattern em um cenário concreto: múltiplos provedores de IA por trás de um único contrato, permitindo trocar ou adicionar integrações sem impactar quem consome a API.
