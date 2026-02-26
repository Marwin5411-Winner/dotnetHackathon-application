using System.ComponentModel.DataAnnotations;

namespace Vocaiton.Models.Auth;

public class RegisterRequest
{
    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Required, MinLength(8)]
    public string Password { get; set; } = "";

    [Required]
    public string AppMode { get; set; } = "recruitee";
}
