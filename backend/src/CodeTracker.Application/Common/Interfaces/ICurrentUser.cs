namespace CodeTracker.Application.Common.Interfaces;

/// <summary>Abstraction over the authenticated principal for the current request.</summary>
public interface ICurrentUser
{
    Guid? UserId { get; }
    string? Email { get; }
    string? Role { get; }
    bool IsAuthenticated { get; }

    /// <summary>Returns the current user id or throws if the request is unauthenticated.</summary>
    Guid GetRequiredUserId();
}
