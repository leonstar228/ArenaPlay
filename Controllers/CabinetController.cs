using ArenaPlay.Data;
using ArenaPlay.Models;
using ArenaPlay.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ArenaPlay.Controllers;

[Authorize]
public class CabinetController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public CabinetController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        var participations = await _context.Participants
            .Include(p => p.Tournament)
            .Where(p => p.UserId == user.Id)
            .OrderByDescending(p => p.RegisteredAt)
            .ToListAsync();

        var vm = new CabinetViewModel
        {
            FullName = user.FullName,
            Nickname = user.Nickname ?? user.UserName ?? "Player",
            TournamentsCount = participations.Count,
            Wins = participations.Sum(p => p.Wins),
            Losses = participations.Sum(p => p.Losses),
            Participations = participations
        };

        return View(vm);
    }
}
