# Multi-Model AI Chatbot

A web-based AI chatbot that integrates multiple large language models (LLMs) through a single user interface. The application supports text-based conversations, image analysis, and context-aware responses.

## Features

- Multiple AI model integration
- Dynamic model selection
- Text-based conversations
- Image analysis with Google Gemini
- In-memory conversation history
- Markdown-formatted responses
- Responsive user interface
- Loading indicators and error handling
- API key management with .NET User Secrets

## Supported AI Models

| Model | API Provider | Capabilities |
|---|---|---|
| Gemini 2.5 Flash | Google Gemini API | Text and image analysis |
| GPT-OSS 20B | Groq API | Text generation |

## Technologies

### Backend

- C#
- ASP.NET Core Web API (.NET 10)
- HttpClient
- System.Text.Json

### Frontend

- HTML
- JavaScript
- Tailwind CSS
- Marked.js

## Architecture

The application uses a modular, interface-based architecture.

```mermaid
flowchart TD
    A[Web Interface] --> B[ASP.NET Core Web API]
    B --> C{Model Selection}
    C --> D[Gemini Service]
    C --> E[Groq Service]
    D --> F[Google Gemini API]
    E --> G[Groq API]
```

Both AI services implement the `IYapayZekaServisi` interface, providing a common abstraction for AI providers and making the application easier to maintain and extend.

## Project Structure

```text
Multi-Model-AI-Chatbot/
├── Controllers/
├── Models/
├── Services/
├── Properties/
├── arayuz/
│   └── index.html
├── screenshots/
│   ├── gemini-chat.png
│   └── gpt-oss-chat.png
├── Program.cs
├── appsettings.json
├── ChatBot.csproj
├── ChatBot.sln
├── .gitignore
└── README.md
```

## Screenshots

### Gemini - Image Analysis

![Gemini Image Analysis](screenshots/gemini-chat.png)

### GPT-OSS - Text Conversation

![GPT-OSS Chat](screenshots/gpt-oss-chat.png)

## Getting Started

### Prerequisites

- .NET 10 SDK
- Gemini API key
- Groq API key

### 1. Clone the Repository

```bash
git clone https://github.com/hilal-saman/Multi-Model-AI-Chatbot.git
cd Multi-Model-AI-Chatbot
```

### 2. Configure API Keys

Obtain your own API keys from:

- [Google AI Studio](https://aistudio.google.com/)
- [Groq Console](https://console.groq.com/)

Configure the API keys using .NET User Secrets:

```bash
dotnet user-secrets init
dotnet user-secrets set "Gemini:APIKey" "YOUR_GEMINI_API_KEY"
dotnet user-secrets set "Groq:APIKey" "YOUR_GROQ_API_KEY"
```

### 3. Run the Backend

```bash
dotnet restore
dotnet run
```

API endpoint:

```text
http://localhost:5127/api/chat
```

### 4. Open the Frontend

Open `arayuz/index.html` in your browser.

Select an AI model and start chatting.

## Security

API keys are stored outside the project directory using .NET User Secrets for local development. Actual API credentials are not included in the repository.

Each user must configure their own API keys before running the application.

## Author

Hilal Şaman