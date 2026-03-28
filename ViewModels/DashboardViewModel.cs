using ArenaPlay.Models;

namespace ArenaPlay.ViewModels;

public class DashboardViewModel
{
    public int TotalTournaments { get; set; }
    public int TotalParticipants { get; set; }
    public int TotalMatches { get; set; }
    public List<Tournament> LatestTournaments { get; set; } = new();
}
