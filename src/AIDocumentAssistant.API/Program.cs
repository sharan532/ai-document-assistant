using AIDocumentAssistant.Application.Interfaces;
using AIDocumentAssistant.Application.Services;
using AIDocumentAssistant.Infrastructure.Data;
using AIDocumentAssistant.Infrastructure.Repositories;
using AIDocumentAssistant.Infrastructure.Services;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using Pgvector.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDbContext<VectorDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("VectorConnection"),
        npgsql => npgsql.UseVector()));

builder.Services.AddScoped<IDocumentRepository, DocumentRepository>();
builder.Services.AddScoped<IDocumentService, DocumentService>();
builder.Services.AddScoped<PdfTextExtractor>();
builder.Services.AddHttpClient<GeminiAiService>();
builder.Services.AddScoped<IAiService, GeminiAiService>();
builder.Services.AddScoped<TextChunker>();
builder.Services.AddHttpClient<IEmbeddingService, GeminiEmbeddingService>();
builder.Services.AddScoped<DocumentChunkRepository>();
builder.Services.AddScoped<IDocumentChunkRepository>(
    provider => provider.GetRequiredService<DocumentChunkRepository>());
builder.Services.AddScoped<IDocumentIndexingService, DocumentIndexingService>();
builder.Services.AddScoped<IDocumentSearchService, DocumentSearchService>();
builder.Services.AddScoped<IDocumentChunkSearchRepository>(
    provider => provider.GetRequiredService<DocumentChunkRepository>());
builder.Services.AddScoped<IVectorChunkRepository, PostgresVectorChunkRepository>();
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularApp", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 25 * 1024 * 1024;
});

builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 25 * 1024 * 1024;
});

var app = builder.Build();

app.UseCors("AngularApp");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
