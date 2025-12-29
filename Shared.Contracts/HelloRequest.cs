using System.ComponentModel.DataAnnotations;

namespace Shared.Contracts;

public sealed class HelloRequest
{
    [Required(ErrorMessage = "Name is required")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 50 characters")]
    public string Name { get; set; } = string.Empty;
}

public class ApiValidationError
{
    public Dictionary<string, string[]> Errors { get; set; } = new();
}
