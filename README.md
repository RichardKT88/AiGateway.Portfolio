# AiGateway.Portfolio

> Web API .NET 10 que consome diferentes provedores de IA (OpenAI, Anthropic) de forma agnóstica, usando `Microsoft.Extensions.AI` (a abstração oficial por trás do Microsoft Agent Framework).

## Sobre o projeto

API que expõe um único endpoint de chat capaz de rotear a requisição para diferentes provedores de IA — sem que o consumidor da API precise conhecer os detalhes de cada integração. O projeto começou com um Strategy Pattern implementado manualmente e foi migrado conscientemente para `Microsoft.Extensions.AI`, a abstração oficial da Microsoft para IA em .NET (base do Microsoft Agent Framework), como forma de demonstrar tanto o entendimento do padrão de design quanto o acompanhamento do ecossistema oficial mais recente.

## Arquitetura e decisões técnicas

- **Abstração de provedor:** `IChatClient` (de `Microsoft.Extensions.AI`) é o contrato único de "completar um chat" — a mesma ideia do Strategy Pattern, só que usando a interface oficial em vez de uma criada manualmente
- **Seleção em runtime via Keyed Services:** cada provedor é registrado no DI com uma chave (`"OpenAI"`, `"Anthropic"`) usando `AddKeyedChatClient` / `AddKeyedSingleton<IChatClient>`, e resolvido dinamicamente a partir do nome recebido na requisição — sem factory manual, usando o mecanismo nativo do .NET (Keyed Services, desde o .NET 8)
- **OpenAI:** usa o client oficial (`OpenAIClient(...).GetChatClient(model).AsIChatClient()`), sem código de integração próprio
- **Anthropic:** ainda não tem pacote oficial da Microsoft, então implementei um `IChatClient` customizado (`AnthropicChatClient`) que conversa diretamente com a API da Anthropic — mantendo o mesmo contrato oficial, só que com implementação própria
- **Trade-off consciente:** com a migração, a camada `AiGateway.Domain` ficou praticamente vazia, já que a abstração de estratégia passou a ser coberta pela interface oficial. Ela permanece no projeto como ponto de extensão para regras de negócio próprias futuras (ex: histórico de conversas, limite de uso por usuário)

```mermaid
flowchart LR
    A[POST /api/chat/provider] --> B[CompleteChatUseCase]
    B --> C{Keyed Service}
    C -->|"OpenAI"| D[OpenAIClient.AsIChatClient]
    C -->|"Anthropic"| E[AnthropicChatClient customizado]
    D --> F[API OpenAI]
    E --> G[API Anthropic]
```

## Por que migrar de um Strategy Pattern manual para o oficial

| | Strategy manual (`IAiChatProvider`) | `Microsoft.Extensions.AI` (`IChatClient`) |
|---|---|---|
| Demonstra | Fundamentos de OOP e design patterns | Conhecimento do ecossistema oficial atual do .NET |
| Manutenção | Você mantém o contrato e a factory | A Microsoft mantém o contrato; você só implementa o provedor que falta |
| Extensibilidade | Nova classe + registro manual | Nova classe + registro via Keyed Services |

O histórico do repositório mantém as duas versões em commits separados — a primeira mostra o padrão sendo construído do zero, a segunda mostra a decisão consciente de adotar a abstração oficial quando ela já existe.

## Tecnologias utilizadas

- .NET 10
- ASP.NET Core Minimal APIs
- Microsoft.Extensions.AI (`IChatClient`, Keyed Services)
- OpenAI SDK oficial
- HttpClientFactory (integração customizada com Anthropic)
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
  AiGateway.Domain/           # ponto de extensão para regras de negócio futuras
  AiGateway.Application/      # caso de uso (CompleteChatUseCase)
  AiGateway.Infrastructure/   # registro dos IChatClient via Keyed Services,
                               # implementação customizada para Anthropic
  AiGateway.Api/               # endpoints REST (minimal API)
tests/
  AiGateway.UnitTests/         # seleção de provedor e caso de uso, com IChatClient fake
```

## Testes

```bash
dotnet test tests/AiGateway.UnitTests
```

Os testes cobrem a resolução do provedor correto via Keyed Services e a orquestração do caso de uso, sem chamar as APIs de IA reais — evitando custo e flakiness em testes.

## Status do projeto

- Em desenvolvimento — projeto de portfólio

## Aprendizados

Esse projeto começou como uma implementação manual do Strategy Pattern e evoluiu para usar `Microsoft.Extensions.AI`, a abstração oficial da Microsoft para IA em .NET. O aprendizado principal foi entender onde vale a pena reinventar (para mostrar domínio de fundamentos) e onde vale a pena adotar o que já existe oficialmente (para evitar reinventar a roda e acompanhar o ecossistema atual) — e documentar essa decisão de forma explícita, já que ela mesma é parte do valor técnico do projeto.