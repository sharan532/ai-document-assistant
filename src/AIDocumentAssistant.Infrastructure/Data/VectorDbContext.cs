using AIDocumentAssistant.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace AIDocumentAssistant.Infrastructure.Data;

public class VectorDbContext : DbContext
{
    public VectorDbContext(DbContextOptions<VectorDbContext> options)
        : base(options)
    {
    }

    public DbSet<VectorDocumentChunk> DocumentChunks =>
        Set<VectorDocumentChunk>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("vector");

        modelBuilder.Entity<VectorDocumentChunk>(entity =>
        {
            entity.ToTable("DocumentChunks");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Content)
                .HasColumnType("text")
                .IsRequired();

            entity.Property(x => x.Embedding)
                .HasColumnType("vector(768)")
                .IsRequired();

            entity.HasIndex(x => new { x.DocumentId, x.ChunkIndex })
                .IsUnique();
        });
    }
}