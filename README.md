# AI Privacy Notice Copilot

An AI-powered assistant that guides non-technical users through creating GDPR-compliant privacy notices via a conversational chat interface.

## Problem Statement

Creating a GDPR-compliant privacy notice is complex — it requires covering 13 mandatory fields from Articles 13 and 14, using correct legal terminology, and ensuring completeness. Small businesses and non-profits often can't afford legal counsel for this. The AI Privacy Notice Copilot solves this by walking users through friendly, one-at-a-time questions, explaining each concept in plain language, and generating a professional, ready-to-use privacy notice.

## What You're Building

A full-stack MVP with:

- **React + TypeScript frontend** — Chat-style UI with progress tracking, Tailwind CSS styling
- **.NET 8 Web API backend** — Manages conversation sessions, orchestrates AI interactions
- **Azure AI Foundry integration** — GPT-4o model for intelligent, context-aware conversations
- **GDPR domain knowledge** — System prompt covering all 13 Article 13/14 required fields

### Architecture

```
User ↔ React SPA (Azure SWA) ↔ .NET 8 Web API (App Service) ↔ Azure AI Foundry
```

### Project Structure

```
├── .github/workflows/deploy.yml    # CI/CD pipeline
├── demo/                           # Test scenarios (3 JSON files)
│   ├── scenario-online-store.json  # ShopWell Ltd — e-commerce
│   ├── scenario-saas-startup.json  # DataDash Inc — B2B SaaS
│   └── scenario-nonprofit.json     # GreenFuture NGO — nonprofit
├── src/
│   ├── backend/
│   │   ├── PrivacyNotice.Api/      # .NET 8 Web API
│   │   │   ├── Endpoints/          # Minimal API endpoints
│   │   │   ├── Models/             # Request/response DTOs
│   │   │   ├── Prompts/            # GDPR system prompt
│   │   │   └── Services/           # Session store & AI Foundry client
│   │   ├── PrivacyNotice.Api.Tests/ # xUnit tests (19 tests)
│   │   ├── Dockerfile
│   │   └── nuget.config
│   └── frontend/                   # React + Vite + TypeScript
│       ├── src/
│       │   ├── components/         # ChatBubble, ProgressBar, TypingIndicator
│       │   ├── pages/              # LandingPage, ChatPage, ResultPage
│       │   ├── __tests__/          # Vitest tests (16 tests)
│       │   ├── api.ts              # Backend API client
│       │   └── types.ts            # TypeScript interfaces
│       └── staticwebapp.config.json
```

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 20+](https://nodejs.org/)
- An [Azure AI Foundry](https://ai.azure.com/) endpoint with a deployed model (e.g., GPT-4o)

## How to Run (Local Development)

### 1. Configure the backend

```bash
cd src/backend/PrivacyNotice.Api

# Set your AI Foundry endpoint (use User Secrets for dev)
dotnet user-secrets init
dotnet user-secrets set "AiFoundry:Endpoint" "https://YOUR-ENDPOINT.inference.ai.azure.com"
dotnet user-secrets set "AiFoundry:ModelId" "gpt-4o"

# Authentication: the app uses Entra ID (DefaultAzureCredential) by default.
# Make sure you're logged in via: az login
# If you prefer API key auth instead, set:
#   dotnet user-secrets set "AiFoundry:ApiKey" "YOUR-API-KEY"
```

### 2. Start the backend

```bash
cd src/backend/PrivacyNotice.Api
dotnet run
# API runs at https://localhost:7290
```

### 3. Start the frontend

```bash
cd src/frontend
npm install
npm run dev
# App runs at http://localhost:5173
```

### 4. Open the app

Navigate to `http://localhost:5173` — click **"Start Building Your Privacy Notice"** and follow the guided conversation.

## Running Tests

### Backend (xUnit — 19 tests)

```bash
cd src/backend/PrivacyNotice.Api.Tests
dotnet test
```

### Frontend (Vitest — 16 tests)

```bash
cd src/frontend
npm test
```

## Test Scenarios

Three demo scenarios in `demo/` simulate real-world use cases:

| Scenario | Organisation | Key Features |
|---|---|---|
| `scenario-online-store.json` | ShopWell Ltd | E-commerce, cookies, payment processor, international transfers |
| `scenario-saas-startup.json` | DataDash Inc | B2B SaaS, sub-processors, DPO, employee data processing |
| `scenario-nonprofit.json` | GreenFuture NGO | Newsletter, donations, Gift Aid, minimal data |

Each JSON contains the 13 GDPR field answers and expected output sections for validation.

## Deploying to Azure

### Backend → Azure App Service

```bash
cd src/backend/PrivacyNotice.Api
az webapp up --name privacy-notice-api --runtime "DOTNETCORE:8.0" --sku B1

# Configure environment variables
az webapp config appsettings set --name privacy-notice-api \
  --settings AiFoundry__Endpoint="https://..." AiFoundry__ApiKey="..." AiFoundry__ModelId="gpt-4o" \
  AllowedOrigins="https://YOUR-SWA-URL.azurestaticapps.net"
```

### Frontend → Azure Static Web App

```bash
cd src/frontend
npm run build   # VITE_API_URL=https://privacy-notice-api.azurewebsites.net
swa deploy ./dist --env production
```

CI/CD is also configured via `.github/workflows/deploy.yml`.

## What Success Looks Like

1. User opens the app and clicks "Start Building Your Privacy Notice"
2. AI Copilot asks guided questions — one at a time, with explanations
3. Progress bar tracks completion across 13 GDPR sections
4. User answers all questions in ~5-10 minutes
5. App generates a complete, formatted privacy notice
6. User copies or downloads the notice as Markdown
7. The notice contains all 13 GDPR Article 13/14 required fields

## API Endpoints

| Method | Path | Description |
|---|---|---|
| `POST` | `/api/chat/start` | Creates a new session, returns AI greeting |
| `POST` | `/api/chat/message` | Sends user message, returns AI response + progress |
| `POST` | `/api/chat/generate` | Triggers final privacy notice generation |
| `GET` | `/api/chat/{sessionId}/history` | Returns full conversation history |