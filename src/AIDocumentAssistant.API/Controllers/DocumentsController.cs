using AIDocumentAssistant.Application.Interfaces;
using AIDocumentAssistant.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace AIDocumentAssistant.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentsController : ControllerBase
{
    private readonly IDocumentService _documentService;
    private readonly PdfTextExtractor _pdfTextExtractor;
    private readonly IDocumentIndexingService _indexingService;

    public DocumentsController(
        IDocumentService documentService,
        IDocumentIndexingService indexingService,
        PdfTextExtractor pdfTextExtractor)
    {
        _documentService = documentService;
        _pdfTextExtractor = pdfTextExtractor;
        _indexingService = indexingService;
    }

   
    [HttpPost("upload")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(25 * 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = 25 * 1024 * 1024)]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("Please upload a valid PDF.");

        if (file.Length > 25 * 1024 * 1024)
            return BadRequest("File size cannot exceed 25 MB.");

        if (!Path.GetExtension(file.FileName)
            .Equals(".pdf", StringComparison.OrdinalIgnoreCase))
            return BadRequest("Only PDF files are allowed.");

        using var stream = file.OpenReadStream();

        var extractedText = _pdfTextExtractor.ExtractText(stream);

        if (string.IsNullOrWhiteSpace(extractedText))
            return BadRequest("No readable text found in the PDF.");

        var result = await _documentService.UploadAsync(
            file.FileName,
            extractedText);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var document = await _documentService.GetByIdAsync(id);

        if (document == null)
            return NotFound("Document not found.");

        return Ok(document);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var documents = await _documentService.GetAllAsync();
        return Ok(documents);
    }

    [HttpPost("{id:guid}/summary")]
    public async Task<IActionResult> GenerateSummary(Guid id)
    {
        var summary = await _documentService.GenerateSummaryAsync(id);

        if (summary == null)
            return NotFound("Document not found.");

        return Ok(new { summary });
    }

    [HttpPost("{id}/ask")]
    public async Task<IActionResult> AskQuestion(
        Guid id,
        [FromBody] AskQuestionRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Question))
            return BadRequest("Question is required.");

        var response = await _documentService.AskQuestionAsync(
            id,
            request.Question);

        if (response == null)
            return NotFound("Document not found.");

        return Ok(response);
    }


    [HttpPost("{id:guid}/index")]
    public async Task<IActionResult> IndexDocument(Guid id)
    {
        try
        {
            var chunksCount =
                await _indexingService.IndexDocumentAsync(id);

            return Ok(new
            {
                message = "Document indexed successfully.",
                chunksCreated = chunksCount
            });
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = "Document not found." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

}
public class AskQuestionRequest
{
    public string Question { get; set; } = string.Empty;
}