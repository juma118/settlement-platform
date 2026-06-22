using Microsoft.EntityFrameworkCore;
using SettlementPlatform.Application.Common.Exceptions;
using SettlementPlatform.Application.Common.Interfaces;
using SettlementPlatform.Domain.Entities;
using SettlementPlatform.Domain.Enums;

namespace SettlementPlatform.Application.Features.Auth;

public class AuthService
{
    private readonly IAppDbContext _db;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtTokenService _jwt;

    public AuthService(IAppDbContext db, IPasswordHasher hasher, IJwtTokenService jwt)
    {
        _db = db;
        _hasher = hasher;
        _jwt = jwt;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        if (await _db.Users.AnyAsync(u => u.Email == email, ct))
            throw new ConflictException($"An account with email '{email}' already exists.");

        var roleName = string.IsNullOrWhiteSpace(request.Role) ? RoleNames.Buyer : request.Role.Trim();
        if (!RoleNames.All.Contains(roleName))
            throw new ValidationException($"Invalid role '{roleName}'. Allowed: {string.Join(", ", RoleNames.All)}.");

        var role = await _db.Roles.FirstOrDefaultAsync(r => r.Name == roleName, ct)
                   ?? throw new NotFoundException("Role", roleName);

        var (hash, salt) = _hasher.Hash(request.Password);
        var user = new User
        {
            Email = email,
            FullName = request.FullName.Trim(),
            PasswordHash = hash,
            PasswordSalt = salt,
            RoleId = role.Id,
            Role = role
        };

        _db.Users.Add(user);
        _db.AuditLogs.Add(new AuditLog
        {
            Action = "Register",
            EntityName = nameof(User),
            EntityId = user.Id.ToString(),
            UserId = user.Id,
            Details = $"Registered as {roleName}"
        });
        await _db.SaveChangesAsync(ct);

        return BuildResponse(user, role.Name);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Email == email, ct);

        if (user is null || !_hasher.Verify(request.Password, user.PasswordHash, user.PasswordSalt))
            throw new ValidationException("Invalid email or password.");

        if (!user.IsActive)
            throw new ValidationException("This account is disabled.");

        return BuildResponse(user, user.Role.Name);
    }

    private AuthResponse BuildResponse(User user, string roleName)
    {
        var (token, expiresAt) = _jwt.CreateToken(user);
        return new AuthResponse
        {
            Token = token,
            ExpiresAt = expiresAt,
            User = new UserDto
            {
                Id = user.Id,
                Email = user.Email,
                FullName = user.FullName,
                Role = roleName
            }
        };
    }
}
