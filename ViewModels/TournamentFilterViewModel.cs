using ArenaPlay.Models;

namespace ArenaPlay.ViewModels;

public class TournamentFilterViewModel
{
    public string? Search { get; set; }
    public TournamentStatus? Status { get; set; }
    public List<Tournament> Tournaments { get; set; } = new();
}
