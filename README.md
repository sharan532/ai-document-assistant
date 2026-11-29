# AI-Powered Document Assistant

An AI-powered document assistant that allows users to upload PDF documents, generate summaries, and ask questions in natural language. Built using **.NET 8, ASP.NET Core Web API, Angular, SQL Server, PostgreSQL with pgvector, and Google Gemini AI**.

The application implements **Retrieval-Augmented Generation (RAG)** with hybrid search to retrieve relevant information from uploaded documents and generate context-aware answers.

## Architecture

![AI Document Assistant Architecture](docs/architecture.png)

The application follows Clean Architecture principles and separates document management, vector storage, AI processing, and presentation responsibilities.

### Architecture Components

| Component | Responsibility |
|---|---|
| Angular | User interface for uploading documents, summaries, and Q&A |
| ASP.NET Core Web API | Handles HTTP requests and coordinates application workflows |
| Application Layer | Application services, interfaces, and DTOs |
| Domain Layer | Core entities and business rules |
| Infrastructure Layer | Database access, repositories, PDF extraction, and Gemini integrations |
| SQL Server | Stores document metadata and extracted document data |
| PostgreSQL + pgvector | Stores vector embeddings and supports vector search |
| Google Gemini | Generates embeddings, summaries, and answers |

## Key Features

- **PDF Upload:** Upload PDF documents through the Angular interface.
- **Text Extraction:** Extract text from PDF files using PdfPig.
- **Text Chunking:** Split extracted text into smaller, overlapping chunks.
- **AI Embeddings:** Generate 768-dimensional embeddings using Google Gemini.
- **Vector Storage:** Store document chunks and embeddings in PostgreSQL using pgvector.
- **Semantic Search:** Retrieve relevant document chunks using vector similarity.
- **Keyword Search:** Search document content using PostgreSQL full-text search.
- **Hybrid Search:** Combine semantic and keyword search results using Reciprocal Rank Fusion (RRF).
- **AI Summarization:** Generate document summaries using Google Gemini.
- **RAG-Based Q&A:** Generate answers using retrieved document context.
- **Source References:** Return retrieved source chunks with relevance scores.
- **REST APIs:** Expose document upload, indexing, summarization, and question-answering endpoints.

## Technology Stack

| Category | Technology |
|---|---|
| Backend | C#, .NET 8, ASP.NET Core Web API |
| Frontend | Angular |
| Architecture | Clean Architecture |
| ORM | Entity Framework Core |
| Relational Database | Microsoft SQL Server |
| Vector Database | PostgreSQL |
| Vector Extension | pgvector |
| AI Model | Google Gemini |
| Embedding Model | Gemini Embedding (`gemini-embedding-001`) |
| PDF Processing | PdfPig |
| API Documentation | Swagger / OpenAPI |
| Version Control | Git and GitHub |

## How It Works

### 1. Document Upload

The user uploads a PDF document through the Angular application. The frontend sends the document to the ASP.NET Core Web API.

### 2. Text Extraction

The backend uses PdfPig to extract text from the uploaded PDF document.

Document metadata and extracted document data are stored in SQL Server.

### 3. Text Chunking

The extracted text is divided into smaller chunks using an overlapping chunking strategy.

Overlapping chunks help preserve context between consecutive sections of the document.

### 4. Embedding Generation

Each text chunk is converted into a numerical vector representation using the Gemini embedding model.

The application uses 768-dimensional embeddings.

### 5. Vector Storage

The generated embeddings and their associated chunk content are stored in PostgreSQL using the pgvector extension.

### 6. Hybrid Search

When a user asks a question, the application:

1. Generates an embedding for the question.
2. Performs vector similarity search using pgvector.
3. Performs keyword search using PostgreSQL full-text search.
4. Combines both result lists using Reciprocal Rank Fusion (RRF).
5. Selects the top relevant chunks.

### 7. Answer Generation

The retrieved chunks are passed to the Gemini language model along with the user's question.

Gemini generates an answer using the supplied document context.

### 8. Source References

The API returns the generated answer along with the retrieved source chunks and their relevance scores.

## RAG Workflow

```text
                 PDF Document
                       |
                       v
                  PDF Upload
                       |
                       v
                 Text Extraction
                    (PdfPig)
                       |
                       v
                  Text Chunking
                       |
                       v
                Gemini Embeddings
                       |
                       v
              PostgreSQL + pgvector
                       |
                       |
              User Asks a Question
                       |
                       v
              Generate Query Embedding
                       |
              +--------+--------+
              |                 |
              v                 v
         Vector Search     Keyword Search
           (pgvector)      (Full-Text Search)
              |                 |
              +--------+--------+
                       |
                       v
                  RRF Fusion
                       |
                       v
               Top Relevant Chunks
                       |
                       v
                 Gemini LLM
                       |
                       v
                Generated Answer
                       |
                       v
             Answer + Source References
```

## Hybrid Search Using Reciprocal Rank Fusion

The application combines two retrieval approaches to improve document search.

**1. Vector Search**

Uses embeddings and cosine distance to retrieve semantically similar chunks, even when the wording of the question differs from the document.

**2. Keyword Search**

Uses PostgreSQL full-text search to identify chunks containing relevant terms from the user's question.

**3. Reciprocal Rank Fusion (RRF)**

Combines the rankings from both retrieval methods.

The RRF score is calculated using:

```text
RRF Score = 1 / (k + Vector Rank)
          + 1 / (k + Keyword Rank)
```

Where:

- `k` is a ranking constant (60 in the current implementation).
- Vector Rank is the position returned by vector search.
- Keyword Rank is the position returned by keyword search.

The combined results are sorted by their RRF scores, and the top-ranked chunks are passed to the Gemini model.

## Database Design

The application uses SQL Server and PostgreSQL for different responsibilities.

### SQL Server

Stores document-related relational data.

**Documents**

Stores document metadata and extracted document information.

**DocumentChunks**

Stores the original document chunk records used by the indexing workflow, including serialized embedding data in the existing SQL Server implementation.

### PostgreSQL + pgvector

Stores vector-search data.

**DocumentChunks**

| Column | Description |
|---|---|
| Id | Unique chunk identifier |
| DocumentId | Associated document identifier |
| Content | Extracted text content |
| Embedding | 768-dimensional vector |
| ChunkIndex | Position of the chunk in the document |

The PostgreSQL table uses the `vector(768)` data type provided by pgvector.

## Project Structure

```text
AI-Document-Assistant/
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
│       └── Persistence/
│
├── ai-document-assistant-ui/
│
├── docs/
│   └── architecture.png
│
└── README.md
```

### Clean Architecture

The backend follows Clean Architecture to separate responsibilities:

- **API Layer:** Handles HTTP requests and responses.
- **Application Layer:** Contains application services, interfaces, and DTOs.
- **Domain Layer:** Contains core business entities and rules.
- **Infrastructure Layer:** Implements repositories, database access, PDF processing, and external AI integrations.

This separation improves maintainability, testability, and flexibility.

## API Endpoints

The application exposes REST APIs for document management and AI operations.

| Method | Endpoint | Description |
|---|---|---|
| POST | `/upload` | Upload a PDF document |
| GET | `/` | Retrieve uploaded documents |
| GET | `/{id}` | Retrieve document details |
| POST | `/{id}/index` | Index document chunks and embeddings |
| POST | `/{id}/summary` | Generate a document summary |
| POST | `/{id}/ask` | Ask a question about a document |

API documentation is available through Swagger when the backend is running in the configured development environment.

## Getting Started

### Prerequisites

Install the following tools:

- .NET 8 SDK
- Node.js version supported by your Angular version
- Angular CLI
- Microsoft SQL Server
- PostgreSQL
- pgvector PostgreSQL extension
- Google Gemini API key
- Visual Studio Code or Visual Studio

### 1. Clone the Repository

```bash
git clone https://github.com/sharan532/ai-document-assistant.git

cd ai-document-assistant
```

### 2. Configure Database Connections

Configure the SQL Server and PostgreSQL connection strings in the backend configuration.

The application uses:

- `DefaultConnection` for SQL Server.
- `VectorConnection` for PostgreSQL.

Example configuration:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "YOUR_SQL_SERVER_CONNECTION_STRING",
    "VectorConnection": "YOUR_POSTGRESQL_CONNECTION_STRING"
  }
}
```

Use your own database credentials. Do not commit passwords or API keys to GitHub.

### 3. Configure Google Gemini

Configure your Gemini API key and the required model settings using .NET User Secrets or environment variables.

Example User Secrets command:

```bash
dotnet user-secrets init --project src/AIDocumentAssistant.API

dotnet user-secrets set "Gemini:ApiKey" "YOUR_GEMINI_API_KEY" --project src/AIDocumentAssistant.API
```

Configure the Gemini model names according to your application settings.

### 4. Configure Databases

Ensure that:

- SQL Server is running and the configured database is available.
- PostgreSQL is running and the configured database is available.
- The pgvector extension is installed and enabled in PostgreSQL.
- The required database schema is created using the project's configured EF Core migrations or database setup.

### 5. Run the Backend

From the repository root:

```bash
dotnet restore

dotnet build

dotnet run --project src/AIDocumentAssistant.API
```

The API runs at:

```text
http://localhost:5254
```

Open Swagger to explore and test the available endpoints.

### 6. Run the Angular Frontend

Open another terminal:

```bash
cd ai-document-assistant-ui

npm install

ng serve
```

Open the Angular application at:

```text
http://localhost:4200
```

## Future Enhancements

Potential improvements for future versions:

- Automated unit and integration testing.
- Polly-based retry policies for external AI API calls.
- Structured logging and distributed tracing.
- Docker Compose for application and database setup.
- Deployment to a cloud environment.
- Performance improvements for document indexing and retrieval.

## Learning Outcomes

This project demonstrates practical implementation of:

- ASP.NET Core Web API development.
- Clean Architecture and dependency injection.
- Entity Framework Core with SQL Server and PostgreSQL.
- PDF text extraction and text chunking.
- Embedding generation and vector databases.
- Semantic search and PostgreSQL full-text search.
- Hybrid retrieval using Reciprocal Rank Fusion.
- Retrieval-Augmented Generation (RAG).
- Integration with Google Gemini AI.
- Angular integration with backend REST APIs.

## Author

**Sharan**

GitHub: [github.com/sharan532](https://github.com/sharan532)

Project Repository: [AI Document Assistant](https://github.com/sharan532/ai-document-assistant)
