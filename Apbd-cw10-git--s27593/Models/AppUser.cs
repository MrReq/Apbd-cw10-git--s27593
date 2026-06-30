using System.ComponentModel.DataAnnotations;

namespace Apbd_cw10_git__s27593.Models;

public class AppUser
{
    public int Id { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    public string Role { get; set; } = "User";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<UserNote> Notes { get; set; } = new List<UserNote>();
}