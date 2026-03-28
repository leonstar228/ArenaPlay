using System.ComponentModel.DataAnnotations;

namespace ArenaPlay.Models;

public class Participant
{
    public int Id { get; set; }

    [Required]
    public int TournamentId { get; set; }
    public Tournament? Tournament { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    [Required]
    [StringLength(50)]
    public string Nickname { get; set; } = string.Empty;

    public int Wins { get; set; }
    public int Losses { get; set; }
    public int PointsScored { get; set; }
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
}
