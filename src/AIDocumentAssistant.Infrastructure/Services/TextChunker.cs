using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AIDocumentAssistant.Infrastructure.Services
{
    public class TextChunker
    {
        public List<string> SplitText(
        string text,
        int chunkSize = 1000,
        int overlap = 150)
        {
            if (string.IsNullOrWhiteSpace(text))
                return new List<string>();

            if (chunkSize <= 0 || overlap < 0 || overlap >= chunkSize)
                throw new ArgumentException("Invalid chunk size or overlap.");

            var chunks = new List<string>();

            int start = 0;

            while (start < text.Length)
            {
                int end = Math.Min(start + chunkSize, text.Length);

                // Try to avoid splitting in the middle of a word.
                if (end < text.Length)
                {
                    int lastSpace = text.LastIndexOf(
                        ' ', end - 1, end - start);

                    if (lastSpace > start + chunkSize / 2)
                        end = lastSpace;
                }

                string chunk = text[start..end].Trim();

                if (!string.IsNullOrWhiteSpace(chunk))
                    chunks.Add(chunk);

                if (end == text.Length)
                    break;

                start = end - overlap;
            }

            return chunks;
        }
    }
}