using System.ComponentModel.DataAnnotations;

namespace CodeTracker.Application.Tags.Dtos;

public record CreateTagRequest
{
    [Required, MaxLength(60)]
    public string Name { get; init; } = string.Empty;

    [RegularExpression("^#(?:[0-9a-fA-F]{3}|[0-9a-fA-F]{6})$", ErrorMessage = "Color must be a hex value like #6366f1.")]
    public string Color { get; init; } = "#6366f1";
}

public record UpdateTagRequest
{
    [Required, MaxLength(60)]
    public string Name { get; init; } = string.Empty;

    [RegularExpression("^#(?:[0-9a-fA-F]{3}|[0-9a-fA-F]{6})$", ErrorMessage = "Color must be a hex value like #6366f1.")]
    public string Color { get; init; } = "#6366f1";
}

public record TagDto(Guid Id, string Name, string Color, int SessionCount);
