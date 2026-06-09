using System.ComponentModel.DataAnnotations;

namespace CodeTracker.Application.Auth.Dtos;

public record RegisterRequest
{
    [Required, EmailAddress, MaxLength(256)]
    public string Email { get; init; } = string.Empty;

    [Required, MaxLength(100)]
    public string DisplayName { get; init; } = string.Empty;

    [Required, MinLength(8), MaxLength(128)]
    public string Password { get; init; } = string.Empty;
}

public record LoginRequest
{
    [Required, EmailAddress]
    public string Email { get; init; } = string.Empty;

    [Required]
    public string Password { get; init; } = string.Empty;
}

public record UserDto(Guid Id, string Email, string DisplayName, string Role);

public record AuthResponse(string AccessToken, DateTime ExpiresAtUtc, UserDto User);
