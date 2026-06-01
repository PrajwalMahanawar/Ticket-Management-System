using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace TicketManagementSystem.ViewModels;

public class TicketAssignViewModel
{
    public int TicketId { get; set; }
    public string TicketTitle { get; set; } = string.Empty;

    [Display(Name = "Assigned agent")]
    public int? AssignedToId { get; set; }

    public List<SelectListItem> Agents { get; set; } = new();
}
