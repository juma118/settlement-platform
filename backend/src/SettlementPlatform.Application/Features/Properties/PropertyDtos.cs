using System.ComponentModel.DataAnnotations;
using SettlementPlatform.Domain.Entities;
using SettlementPlatform.Domain.Enums;

namespace SettlementPlatform.Application.Features.Properties;

public record PropertyDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string Address { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public PropertyStatus Status { get; init; }
    public string? ImageUrl { get; init; }
    public Guid OwnerId { get; init; }
    public string OwnerName { get; init; } = string.Empty;
    public DateTimeOffset CreatedAt { get; init; }

    public static PropertyDto FromEntity(Property p) => new()
    {
        Id = p.Id,
        Title = p.Title,
        Description = p.Description,
        Address = p.Address,
        City = p.City,
        Price = p.Price,
        Status = p.Status,
        ImageUrl = p.ImageUrl,
        OwnerId = p.OwnerId,
        OwnerName = p.Owner?.FullName ?? string.Empty,
        CreatedAt = p.CreatedAt
    };
}

public record CreatePropertyRequest
{
    [Required, MinLength(3)]
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    [Required]
    public string Address { get; init; } = string.Empty;
    [Required]
    public string City { get; init; } = string.Empty;
    [Range(0, double.MaxValue)]
    public decimal Price { get; init; }
    public string? ImageUrl { get; init; }
}

public record UpdatePropertyRequest
{
    [Required, MinLength(3)]
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    [Required]
    public string Address { get; init; } = string.Empty;
    [Required]
    public string City { get; init; } = string.Empty;
    [Range(0, double.MaxValue)]
    public decimal Price { get; init; }
    public PropertyStatus Status { get; init; }
    public string? ImageUrl { get; init; }
}
