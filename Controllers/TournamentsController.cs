using ArenaPlay.Data;
using ArenaPlay.Models;
using ArenaPlay.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ArenaPlay.Controllers;

public class TournamentsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public TournamentsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(string? search, TournamentStatus? status)
    {
        var query = _context.Tournaments
            .Include(t => t.Participants)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(t => t.Title.Contains(search) || (t.Description ?? string.Empty).Contains(search));
        }

        if (status.HasValue)
        {
            query = query.Where(t => t.Status == status.Value);
        }

        var vm = new TournamentFilterViewModel
        {
            Search = search,
            Status = status,
            Tournaments = await query.OrderBy(t => t.StartDate).ToListAsync()
        };

        return View(vm);
    }

    public async Task<IActionResult> Details(int id)
    {
        var tournament = await _context.Tournaments
            .Include(t => t.Participants)
                .ThenInclude(p => p.User)
            .Include(t => t.Matches)
                .ThenInclude(m => m.Participant1)
            .Include(t => t.Matches)
                .ThenInclude(m => m.Participant2)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (tournament is null)
        {
            return NotFound();
        }

        return View(tournament);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(Tournament tournament)
    {
        if (!ModelState.IsValid)
        {
            return View(tournament);
        }

        _context.Tournaments.Add(tournament);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var tournament = await _context.Tournaments.FindAsync(id);
        if (tournament is null)
        {
            return NotFound();
        }

        return View(tournament);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(Tournament tournament)
    {
        if (!ModelState.IsValid)
        {
            return View(tournament);
        }

        _context.Tournaments.Update(tournament);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(int tournamentId, string nickname)
    {
        var tournament = await _context.Tournaments
            .Include(t => t.Participants)
            .FirstOrDefaultAsync(t => t.Id == tournamentId);

        if (tournament is null)
        {
            return NotFound();
        }

        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        var alreadyRegistered = await _context.Participants
            .AnyAsync(p => p.TournamentId == tournamentId && p.UserId == user.Id);

        if (alreadyRegistered)
        {
            TempData["Error"] = "Ви вже зареєстровані на цей турнір.";
            return RedirectToAction(nameof(Details), new { id = tournamentId });
        }

        if (tournament.Participants.Count >= tournament.MaxParticipants)
        {
            TempData["Error"] = "Досягнуто ліміту учасників.";
            return RedirectToAction(nameof(Details), new { id = tournamentId });
        }

        if (string.IsNullOrWhiteSpace(nickname))
        {
            nickname = user.Nickname ?? user.UserName ?? "Player";
        }

        var participant = new Participant
        {
            TournamentId = tournamentId,
            UserId = user.Id,
            Nickname = nickname
        };

        _context.Participants.Add(participant);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Реєстрація на турнір успішна.";
        return RedirectToAction(nameof(Details), new { id = tournamentId });
    }
}
