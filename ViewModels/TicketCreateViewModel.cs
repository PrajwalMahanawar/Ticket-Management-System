using System.ComponentModel.DataAnnotations;
using TicketManagementSystem.Models;

namespace TicketManagementSystem.ViewModels;

public class TicketCreateViewModel
{
    [Required, StringLength(160)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public TicketPriority Priority { get; set; } = TicketPriority.Medium;
}
