using System.ComponentModel.DataAnnotations;
namespace SkillSnaps.Shared.Auth;

public class RegisterDto
{
    [Required]
    public string Email { get; set; } = null!;
    [Required]
    public string Password { get; set; } = null!;
}