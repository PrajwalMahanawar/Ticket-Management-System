using System.ComponentModel.DataAnnotations;

namespace TicketManagementSystem.Models;

public class AppUser
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(160)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Password { get; set; } = string.Empty;

    [Required]
    public UserRole Role { get; set; } = UserRole.User;
}

public enum UserRole
{
    User = 1,
    Agent = 2,
    Admin = 3
}
