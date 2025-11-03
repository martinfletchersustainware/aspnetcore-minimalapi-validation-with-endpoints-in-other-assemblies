using System.ComponentModel.DataAnnotations;

namespace ValidationTest.Endpoints;

public sealed record NoteOtherAssembly
{
    [Required]
    [MaxLength(5)]
    public string Title { get; init; } = null!;
}
