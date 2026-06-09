using CodeTracker.Domain.Entities;

namespace CodeTracker.Application.Common.Interfaces;

public record GeneratedToken(string AccessToken, DateTime ExpiresAtUtc);

public interface IJwtTokenGenerator
{
    GeneratedToken Generate(User user);
}
