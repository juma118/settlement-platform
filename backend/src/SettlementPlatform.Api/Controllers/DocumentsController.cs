using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SettlementPlatform.Application.Features.Documents;
using SettlementPlatform.Domain.Enums;

namespace SettlementPlatform.Api.Controllers;

[ApiController]
[Route("api/documents")]
[Authorize]
public class DocumentsController : ControllerBase
{
    private readonly DocumentService _documents;

    public DocumentsController(DocumentService documents) => _documents = documents;

    [HttpPatch("{id:guid}/status")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Agent}")]
    public async Task<ActionResult<DocumentDto>> UpdateStatus(Guid id, UpdateDocumentStatusRequest request, CancellationToken ct)
        => Ok(await _documents.UpdateStatusAsync(id, request, ct));
}
