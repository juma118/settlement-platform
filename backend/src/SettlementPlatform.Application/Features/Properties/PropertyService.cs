using Microsoft.EntityFrameworkCore;
using SettlementPlatform.Application.Common.Exceptions;
using SettlementPlatform.Application.Common.Interfaces;
using SettlementPlatform.Domain.Entities;

namespace SettlementPlatform.Application.Features.Properties;

public class PropertyService
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUser _currentUser;

    public PropertyService(IAppDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<PropertyDto>> GetAllAsync(string? city, CancellationToken ct = default)
    {
        var query = _db.Properties.Include(p => p.Owner).AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(city))
            query = query.Where(p => p.City == city);

        var items = await query.OrderByDescending(p => p.CreatedAt).ToListAsync(ct);
        return items.Select(PropertyDto.FromEntity).ToList();
    }

    public async Task<PropertyDto> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var property = await _db.Properties.Include(p => p.Owner)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, ct)
            ?? throw new NotFoundException(nameof(Property), id);

        return PropertyDto.FromEntity(property);
    }

    public async Task<PropertyDto> CreateAsync(CreatePropertyRequest request, CancellationToken ct = default)
    {
        var ownerId = _currentUser.UserId ?? throw new ValidationException("Authentication required.");

        var property = new Property
        {
            Title = request.Title.Trim(),
            Description = request.Description,
            Address = request.Address.Trim(),
            City = request.City.Trim(),
            Price = request.Price,
            ImageUrl = request.ImageUrl,
            OwnerId = ownerId
        };

        _db.Properties.Add(property);
        await _db.SaveChangesAsync(ct);

        return await GetByIdAsync(property.Id, ct);
    }

    public async Task<PropertyDto> UpdateAsync(Guid id, UpdatePropertyRequest request, CancellationToken ct = default)
    {
        var property = await _db.Properties.FirstOrDefaultAsync(p => p.Id == id, ct)
            ?? throw new NotFoundException(nameof(Property), id);

        property.Title = request.Title.Trim();
        property.Description = request.Description;
        property.Address = request.Address.Trim();
        property.City = request.City.Trim();
        property.Price = request.Price;
        property.Status = request.Status;
        property.ImageUrl = request.ImageUrl;
        property.UpdatedAt = DateTimeOffset.UtcNow;

        await _db.SaveChangesAsync(ct);
        return await GetByIdAsync(property.Id, ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var property = await _db.Properties.FirstOrDefaultAsync(p => p.Id == id, ct)
            ?? throw new NotFoundException(nameof(Property), id);

        if (await _db.Transactions.AnyAsync(t => t.PropertyId == id, ct))
            throw new ConflictException("Cannot delete a property that has associated transactions.");

        _db.Properties.Remove(property);
        await _db.SaveChangesAsync(ct);
    }
}
