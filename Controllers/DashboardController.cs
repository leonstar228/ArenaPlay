using ArenaPlay.Data;
using ArenaPlay.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ArenaPlay.Controllers;

[Authorize(Roles = "Admin")]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _context;

    public DashboardController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var vm = new DashboardViewModel
        {
            TotalTournaments = await _context.Tournaments.CountAsync(),
            TotalParticipants = await _context.Participants.CountAsync(),
            TotalMatches = await _context.Matches.CountAsync(),
            LatestTournaments = await _context.Tournaments
                .OrderByDescending(t => t.Id)
                .Take(5)
                .ToListAsync()
        };

        return View(vm);
    }
}
