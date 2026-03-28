using ArenaPlay.Models;

namespace ArenaPlay.ViewModels;

public class CabinetViewModel
{
    public string FullName { get; set; } = string.Empty;
    public string Nickname { get; set; } = string.Empty;
    public int TournamentsCount { get; set; }
    public int Wins { get; set; }
    public int Losses { get; set; }
    public List<Participant> Participations { get; set; } = new();
}
