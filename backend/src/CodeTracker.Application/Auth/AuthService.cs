using CodeTracker.Application.Auth.Dtos;
using CodeTracker.Application.Common.Exceptions;
using CodeTracker.Application.Common.Interfaces;
using CodeTracker.Domain.Entities;
using CodeTracker.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CodeTracker.Application.Auth;

public class AuthService : IAuthService
{
    private readonly IApplicationDbContext _db;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _tokenGenerator;
    private readonly ICurrentUser _currentUser;

    public AuthService(
        IApplicationDbContext db,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator tokenGenerator,
        ICurrentUser currentUser)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _tokenGenerator = tokenGenerator;
        _currentUser = currentUser;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var exists = await _db.Users.AnyAsync(u => u.Email == email, ct);
        if (exists)
            throw new ConflictException("An account with that email already exists.");

        // First registered account becomes an Admin so RBAC is demonstrable out of the box.
        var isFirstUser = !await _db.Users.AnyAsync(ct);

        var user = new User
        {
            Email = email,
            DisplayName = request.DisplayName.Trim(),
            PasswordHash = _passwordHasher.Hash(request.Password),
            Role = isFirstUser ? UserRoles.Admin : UserRoles.User,
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync(ct);

        return BuildAuthResponse(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email, ct);
        if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedException("Invalid email or password.");

        return BuildAuthResponse(user);
    }

    public async Task<UserDto> GetCurrentUserAsync(CancellationToken ct = default)
    {
        var userId = _currentUser.GetRequiredUserId();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId, ct)
            ?? throw new NotFoundException(nameof(User), userId);

        return new UserDto(user.Id, user.Email, user.DisplayName, user.Role);
    }

    private AuthResponse BuildAuthResponse(User user)
    {
        var token = _tokenGenerator.Generate(user);
        var dto = new UserDto(user.Id, user.Email, user.DisplayName, user.Role);
        return new AuthResponse(token.AccessToken, token.ExpiresAtUtc, dto);
    }
}
