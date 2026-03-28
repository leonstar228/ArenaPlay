using ArenaPlay.Data;
using ArenaPlay.Models;
using ArenaPlay.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ArenaPlay.Controllers;

[Authorize]
public class MatchesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly INetService _netService;

    public MatchesController(ApplicationDbContext context, INetService netService)
    {
        _context = context;
        _netService = netService;
    }

    public async Task<IActionResult> Index(int tournamentId)
    {
        var tournament = await _context.Tournaments
            .Include(t => t.Matches)
                .ThenInclude(m => m.Participant1)
            .Include(t => t.Matches)
                .ThenInclude(m => m.Participant2)
            .FirstOrDefaultAsync(t => t.Id == tournamentId);

        if (tournament is null)
        {
            return NotFound();
        }

        return View(tournament);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Generate(int tournamentId, bool shuffle = true)
    {
        var tournament = await _context.Tournaments
            .Include(t => t.Participants)
            .Include(t => t.Matches)
            .FirstOrDefaultAsync(t => t.Id == tournamentId);

        if (tournament is null)
        {
            return NotFound();
        }

        if (tournament.Matches.Any())
        {
            TempData["Error"] = "Сітка вже згенерована.";
            return RedirectToAction(nameof(Index), new { tournamentId });
        }

        if (tournament.Participants.Count < 2)
        {
            TempData["Error"] = "Потрібно мінімум 2 учасники.";
            return RedirectToAction(nameof(Index), new { tournamentId });
        }

        var matches = await _netService.GenerateBracketAsync(tournament, tournament.Participants.ToList(), shuffle);
        _context.Matches.AddRange(matches);
        tournament.Status = TournamentStatus.Active;
        await _context.SaveChangesAsync();

        TempData["Success"] = "Сітку турніру створено.";
        return RedirectToAction(nameof(Index), new { tournamentId });
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var match = await _context.Matches
            .Include(m => m.Participant1)
            .Include(m => m.Participant2)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (match is null)
        {
            return NotFound();
        }

        return View(match);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, int score1, int score2)
    {
        var match = await _context.Matches
            .Include(m => m.Participant1)
            .Include(m => m.Participant2)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (match is null)
        {
            return NotFound();
        }

        if (match.Participant1Id is null || match.Participant2Id is null)
        {
            TempData["Error"] = "Неможливо ввести результат для технічного матчу.";
            return RedirectToAction(nameof(Index), new { tournamentId = match.TournamentId });
        }

        if (score1 == score2)
        {
            ModelState.AddModelError(string.Empty, "Нічия не допускається.");
            return View(match);
        }

        match.Score1 = score1;
        match.Score2 = score2;
        match.WinnerId = score1 > score2 ? match.Participant1Id : match.Participant2Id;
        match.Status = MatchStatus.Finished;
        match.PlayedAt = DateTime.UtcNow;

        var p1 = await _context.Participants.FindAsync(match.Participant1Id);
        var p2 = await _context.Participants.FindAsync(match.Participant2Id);

        if (p1 is not null && p2 is not null)
        {
            p1.PointsScored += score1;
            p2.PointsScored += score2;

            if (match.WinnerId == p1.Id)
            {
                p1.Wins++;
                p2.Losses++;
            }
            else
            {
                p2.Wins++;
                p1.Losses++;
            }
        }

        await _context.SaveChangesAsync();
        TempData["Success"] = "Результат матчу оновлено.";
        return RedirectToAction(nameof(Index), new { tournamentId = match.TournamentId });
    }
}
