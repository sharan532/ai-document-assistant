using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AIDocumentAssistant.Application.DTOs
{
    public class RetrievedChunkDto
    {
        public int ChunkIndex { get; set; }
        public string Content { get; set; } = string.Empty;
        public double SimilarityScore { get; set; }
    }
}