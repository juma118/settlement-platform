using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SettlementPlatform.Application.Features.Properties;
using SettlementPlatform.Domain.Enums;

namespace SettlementPlatform.Api.Controllers;

[ApiController]
[Route("api/properties")]
[Authorize]
public class PropertiesController : ControllerBase
{
    private readonly PropertyService _properties;

    public PropertiesController(PropertyService properties) => _properties = properties;

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<PropertyDto>>> GetAll([FromQuery] string? city, CancellationToken ct)
        => Ok(await _properties.GetAllAsync(city, ct));

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<PropertyDto>> GetById(Guid id, CancellationToken ct)
        => Ok(await _properties.GetByIdAsync(id, ct));

    [HttpPost]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Agent},{RoleNames.Seller}")]
    public async Task<ActionResult<PropertyDto>> Create(CreatePropertyRequest request, CancellationToken ct)
    {
        var created = await _properties.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Agent},{RoleNames.Seller}")]
    public async Task<ActionResult<PropertyDto>> Update(Guid id, UpdatePropertyRequest request, CancellationToken ct)
        => Ok(await _properties.UpdateAsync(id, request, ct));

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Agent}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _properties.DeleteAsync(id, ct);
        return NoContent();
    }
}
