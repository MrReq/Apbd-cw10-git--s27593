using System.Security.Claims;
using Apbd_cw10_git__s27593.Data;
using Apbd_cw10_git__s27593.Models;
using Apbd_cw10_git__s27593.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Apbd_cw10_git__s27593.Controllers;

[Authorize]
public class NotesController : Controller
{
    private readonly AppDbContext _context;

    public NotesController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var notes = await _context.UserNotes
            .Where(n => n.AppUserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();

        return View(notes);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateNoteViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var note = new UserNote
        {
            Title = model.Title,
            Content = model.Content,
            AppUserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        _context.UserNotes.Add(note);

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}