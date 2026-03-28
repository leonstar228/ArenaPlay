using System.ComponentModel.DataAnnotations;

namespace ArenaPlay.Models;

public class Tournament
{
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Required]
    public DateTime StartDate { get; set; }

    [Required]
    public DateTime EndDate { get; set; }

    [Range(2, 128)]
    public int MaxParticipants { get; set; }

    public TournamentStatus Status { get; set; } = TournamentStatus.Await;

    public bool AllowRandomSeeding { get; set; } = true;

    public ICollection<Participant> Participants { get; set; } = new List<Participant>();
    public ICollection<Match> Matches { get; set; } = new List<Match>();
}
