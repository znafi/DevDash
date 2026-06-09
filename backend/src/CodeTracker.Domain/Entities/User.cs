using CodeTracker.Domain.Common;
using CodeTracker.Domain.Enums;

namespace CodeTracker.Domain.Entities;

public class User : BaseEntity
{
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>Role used for RBAC. Defaults to a standard user.</summary>
    public string Role { get; set; } = UserRoles.User;

    public ICollection<Session> Sessions { get; set; } = new List<Session>();
    public ICollection<Tag> Tags { get; set; } = new List<Tag>();
}
