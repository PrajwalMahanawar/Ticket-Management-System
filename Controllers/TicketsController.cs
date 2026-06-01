using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TicketManagementSystem.Data;
using TicketManagementSystem.Models;
using TicketManagementSystem.ViewModels;

namespace TicketManagementSystem.Controllers;

[Authorize]
public class TicketsController : Controller
{
    private readonly ApplicationDbContext _context;

    public TicketsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var userId = CurrentUserId();
        var isPrivileged = User.IsInRole(UserRole.Admin.ToString()) || User.IsInRole(UserRole.Agent.ToString());

        var tickets = _context.Tickets
            .Include(ticket => ticket.CreatedBy)
            .Include(ticket => ticket.AssignedTo)
            .AsQueryable();

        if (!isPrivileged)
        {
            tickets = tickets.Where(ticket => ticket.CreatedById == userId);
        }

        return View(await tickets.OrderByDescending(ticket => ticket.CreatedAt).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var ticket = await _context.Tickets
            .Include(item => item.CreatedBy)
            .Include(item => item.AssignedTo)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (ticket is null || !CanView(ticket))
        {
            return NotFound();
        }

        return View(ticket);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new TicketCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TicketCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var ticket = new Ticket
        {
            Title = model.Title,
            Description = model.Description,
            Priority = model.Priority,
            CreatedById = CurrentUserId(),
            CreatedAt = DateTime.UtcNow
        };

        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id = ticket.Id });
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Assign(int id)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket is null)
        {
            return NotFound();
        }

        return View(await BuildAssignViewModel(ticket));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Assign(TicketAssignViewModel model)
    {
        var ticket = await _context.Tickets.FindAsync(model.TicketId);
        if (ticket is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(await BuildAssignViewModel(ticket));
        }

        ticket.AssignedToId = model.AssignedToId;
        ticket.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id = ticket.Id });
    }

    [Authorize(Roles = "Admin,Agent")]
    [HttpGet]
    public async Task<IActionResult> UpdateStatus(int id)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket is null)
        {
            return NotFound();
        }

        return View(new TicketStatusViewModel
        {
            TicketId = ticket.Id,
            TicketTitle = ticket.Title,
            Status = ticket.Status
        });
    }

    [Authorize(Roles = "Admin,Agent")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(TicketStatusViewModel model)
    {
        var ticket = await _context.Tickets.FindAsync(model.TicketId);
        if (ticket is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            model.TicketTitle = ticket.Title;
            return View(model);
        }

        ticket.Status = model.Status;
        ticket.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id = ticket.Id });
    }

    public IActionResult Error()
    {
        return View();
    }

    private int CurrentUserId()
    {
        return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }

    private bool CanView(Ticket ticket)
    {
        return User.IsInRole(UserRole.Admin.ToString())
            || User.IsInRole(UserRole.Agent.ToString())
            || ticket.CreatedById == CurrentUserId();
    }

    private async Task<TicketAssignViewModel> BuildAssignViewModel(Ticket ticket)
    {
        var agents = await _context.Users
            .Where(user => user.Role == UserRole.Agent || user.Role == UserRole.Admin)
            .OrderBy(user => user.Name)
            .Select(user => new SelectListItem(user.Name, user.Id.ToString()))
            .ToListAsync();

        return new TicketAssignViewModel
        {
            TicketId = ticket.Id,
            TicketTitle = ticket.Title,
            AssignedToId = ticket.AssignedToId,
            Agents = agents
        };
    }
}
