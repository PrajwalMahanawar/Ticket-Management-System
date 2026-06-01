using System.ComponentModel.DataAnnotations;
using TicketManagementSystem.Models;

namespace TicketManagementSystem.ViewModels;

public class TicketStatusViewModel
{
    public int TicketId { get; set; }
    public string TicketTitle { get; set; } = string.Empty;

    [Required]
    public TicketStatus Status { get; set; }
}
