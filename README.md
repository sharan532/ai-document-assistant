# AI-Powered Document Assistant

An AI-powered document assistant that allows users to upload PDF documents and ask questions about their content. Built using **ASP.NET Core Web API, Angular, SQL Server, and Google Gemini**, this application uses Retrieval-Augmented Generation (RAG) to retrieve relevant document information and generate context-aware answers.

## Overview

The AI Document Assistant simplifies the process of understanding large documents. Instead of manually searching through PDFs, users can upload a document, ask questions in natural language, and receive answers based on the document's actual content.

The application uses semantic search and AI-powered question answering to retrieve relevant information and provide transparent answers with source references.

## Architecture Diagram

The following diagram illustrates the system architecture,
Clean Architecture layers, and RAG workflow.

![AI Document Assistant Architecture](docs/architecture.png)

## Key Features

- **PDF Upload:** Upload PDF documents through an Angular interface.
- **Text Extraction:** Extract text from PDF documents using .NET.
- **Text Chunking:** Split extracted text into smaller chunks with overlapping content.
- **AI Embeddings:** Generate vector embeddings using Google Gemini.
- **Semantic Search:** Identify relevant document chunks using cosine similarity.
- **RAG-Based Question Answering:** Generate context-aware answers using retrieved document content.
- **Source References:** Display the retrieved text chunks and their similarity scores alongside AI-generated answers.
- **Document Management:** Store document information and extracted content in SQL Server.
- **Indexing Status:** Track document indexing progress.

## Technology Stack

| Category | Technologies |
|---|---|
| Frontend | Angular, TypeScript, HTML, SCSS |
| Backend | C#, ASP.NET Core Web API, .NET 8 |
| Database | Microsoft SQL Server |
| ORM | Entity Framework Core |
| AI Model | Google Gemini |
| Embedding Model | Gemini Embedding |
| PDF Processing | PdfPig |
| Architecture | Clean Architecture |
| API Testing | Swagger / OpenAPI |
| Version Control | Git, GitHub |

## System Architecture

The application follows Clean Architecture principles to separate business logic, application services, infrastructure implementations, and API responsibilities.

```text
AI Document Assistant
│
├── Angular Frontend
│   ├── Document Upload
│   ├── Document List
│   └── Question & Answer Interface
│
└── ASP.NET Core Web API
    │
    ├── API Layer
    │   └── DocumentsController
    │
    ├── Application Layer
    │   ├── Interfaces
    │   ├── DTOs
    │   └── Application Services
    │
    ├── Domain Layer
    │   └── Entities
    │
    └── Infrastructure Layer
        ├── Repositories
        ├── PDF Text Extraction
        ├── Text Chunking
        ├── Gemini Integration
        └── Semantic Search

             │
             ▼
        SQL Server
```

## How It Works

The application uses a Retrieval-Augmented Generation (RAG) pipeline.

### 1. Document Upload

The user uploads a PDF document through the Angular frontend. The file is sent to the ASP.NET Core Web API.

### 2. Text Extraction

The backend extracts the document's text using PdfPig and stores the document information in SQL Server.

### 3. Text Chunking

The extracted text is divided into smaller chunks with overlapping content.

Chunking helps the application retrieve specific sections of a document instead of processing the entire document for every question.

### 4. Embedding Generation

Each text chunk is converted into a numerical vector representation using the Google Gemini embedding model.

The generated embeddings are stored in SQL Server alongside their corresponding text chunks.

### 5. Semantic Search

When a user asks a question:

1. The question is converted into an embedding.
2. The application compares the question embedding with stored document embeddings.
3. Cosine similarity is used to calculate relevance scores.
4. The highest-scoring chunks above the configured similarity threshold are selected.

### 6. AI-Powered Answer Generation

The retrieved chunks are passed as context to Google Gemini.

Gemini generates an answer based on the retrieved document content rather than relying only on general knowledge.

### 7. Source References

The application returns the generated answer along with the retrieved source chunks and their similarity scores.

This helps users understand which parts of the document were used to generate the answer.

## RAG Workflow

```text
              PDF Upload
                  │
                  ▼
          ASP.NET Core API
                  │
                  ▼
           PDF Text Extraction
                  │
                  ▼
             Text Chunking
                  │
                  ▼
          Gemini Embeddings
                  │
                  ▼
       Store Chunks + Embeddings
             in SQL Server


             User Question
                  │
                  ▼
          Generate Query Embedding
                  │
                  ▼
        Cosine Similarity Search
                  │
                  ▼
        Retrieve Relevant Chunks
                  │
                  ▼
         Gemini Answer Generation
                  │
                  ▼
         Answer + Source References
                  │
                  ▼
             Angular UI
```

## Database Design

The application uses SQL Server with Entity Framework Core.

### Documents

Stores uploaded document information.

| Column | Description |
|---|---|
| Id | Unique document identifier |
| FileName | Uploaded document name |
| ExtractedText | Extracted PDF text |
| UploadedAtUtc | Document upload timestamp |
| IndexingStatus | Document indexing status |

### DocumentChunks

Stores the individual text chunks and their embeddings.

| Column | Description |
|---|---|
| Id | Unique chunk identifier |
| DocumentId | Associated document identifier |
| Content | Extracted text chunk |
| EmbeddingJson | Serialized embedding vector |
| ChunkIndex | Position of the chunk in the document |

## API Endpoints

Base URL: `http://localhost:5254/api/Documents`

| Method | Endpoint | Description |
|---|---|---|
| POST | `/upload` | Upload a PDF document |
| GET | `/` | Retrieve all documents |
| GET | `/{id}` | Retrieve a document by ID |
| POST | `/{id}/index` | Generate and store document embeddings |
| POST | `/{id}/summary` | Generate a document summary |
| POST | `/{id}/ask` | Ask questions about a document |

Swagger is available when running the backend, allowing API endpoints to be explored and tested.

## Project Structure

```text
AIDocumentAssistant/
│
├── src/
│   ├── AIDocumentAssistant.API/
│   │   ├── Controllers/
│   │   ├── Program.cs
│   │   └── appsettings.json
│   │
│   ├── AIDocumentAssistant.Application/
│   │   ├── DTOs/
│   │   ├── Interfaces/
│   │   └── Services/
│   │
│   ├── AIDocumentAssistant.Domain/
│   │   └── Entities/
│   │
│   └── AIDocumentAssistant.Infrastructure/
│       ├── Data/
│       ├── Repositories/
│       ├── Services/
│       └── Data/Migrations/
│
└── ai-document-assistant-ui/
    ├── src/
    └── angular.json
```

## Getting Started

### Prerequisites

Install the following before running the application:

- .NET 8 SDK
- Node.js and npm (compatible with your Angular CLI version)
- Angular CLI
- SQL Server Developer Edition or another compatible SQL Server instance
- Google Gemini API key
- Visual Studio Code or Visual Studio

### 1. Clone the Repository

```bash
git clone https://github.com/sharan532/ai-document-assistant.git

cd ai-document-assistant
```

### 2. Configure the Database

Update the SQL Server connection string in the backend configuration.

Configure the `DefaultConnection` connection string in `appsettings.json` or through another secure configuration provider.

### 3. Configure Gemini API Key

Use .NET User Secrets to store your Gemini API key:

```bash
dotnet user-secrets set "Gemini:ApiKey" "YOUR_GEMINI_API_KEY" --project src/AIDocumentAssistant.API
```

Do not commit API keys or other secrets to GitHub.

Ensure your Gemini model and embedding model settings are configured correctly in the backend configuration.

### 4. Apply Database Migrations

From the solution root:

```bash
dotnet ef database update --project src/AIDocumentAssistant.Infrastructure --startup-project src/AIDocumentAssistant.API
```

### 5. Run the Backend

```bash
dotnet run --project src/AIDocumentAssistant.API
```

The API will be available at:

```text
http://localhost:5254
```

Open Swagger to explore the API endpoints.

### 6. Run the Angular Frontend

Open another terminal:

```bash
cd ai-document-assistant-ui
```

Install dependencies:

```bash
npm install
```

Start the Angular application:

```bash
ng serve
```

Open the application in your browser:

```text
http://localhost:4200
```

## Example Usage

1. Open the Angular application.
2. Upload a PDF document.
3. Wait for document indexing to complete.
4. Select the uploaded document.
5. Enter a question related to the document.
6. View the AI-generated answer.
7. Review the source chunks and similarity scores.

## Important Concepts Demonstrated

This project demonstrates practical implementation of:

- Clean Architecture in ASP.NET Core.
- REST API development using .NET 8.
- Dependency Injection and service abstractions.
- Entity Framework Core and SQL Server persistence.
- PDF text extraction and processing.
- Text chunking and overlapping strategies.
- Vector embeddings and semantic search.
- Cosine similarity calculations.
- Retrieval-Augmented Generation (RAG).
- Integration with external AI APIs.
- Angular frontend integration with REST APIs.

## Future Enhancements

Potential improvements for future versions:

- Support for multiple document formats.
- Document-level access control and authentication.
- Dedicated vector database integration.
- Streaming AI responses.
- Conversation history.
- Advanced document filtering and retrieval.
- Automated unit and integration testing.

## Author

**Sharan**

Software Engineer | .NET | Angular | SQL Server | AI Integration

GitHub: [sharan532](https://github.com/sharan532)

---

*Built as a hands-on full-stack project to explore practical AI integration, semantic search, and Retrieval-Augmented Generation using the .NET ecosystem.*
