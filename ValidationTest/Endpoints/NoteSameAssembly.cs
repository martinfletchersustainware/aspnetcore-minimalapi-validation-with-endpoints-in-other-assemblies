using System.ComponentModel.DataAnnotations;

public sealed record NoteSameAssembly
{
    [Required]
    [MaxLength(5)]
    public string Title { get; init; } = null!;
}