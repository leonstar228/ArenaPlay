using System.ComponentModel.DataAnnotations;

namespace ArenaPlay.Models;

public class Match
{
    public int Id { get; set; }

    [Required]
    public int TournamentId { get; set; }
    public Tournament? Tournament { get; set; }

    public int? Participant1Id { get; set; }
    public Participant? Participant1 { get; set; }

    public int? Participant2Id { get; set; }
    public Participant? Participant2 { get; set; }

    public int RoundNumber { get; set; }
    public int MatchNumber { get; set; }

    public int? Score1 { get; set; }
    public int? Score2 { get; set; }

    public int? WinnerId { get; set; }
    public Participant? Winner { get; set; }

    public MatchStatus Status { get; set; } = MatchStatus.Await;
    public DateTime? PlayedAt { get; set; }
}
