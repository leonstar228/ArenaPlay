using ArenaPlay.Models;

namespace ArenaPlay.Services;

public class NetService : INetService
{
    public Task<List<Match>> GenerateBracketAsync(Tournament tournament, List<Participant> participants, bool shuffle)
    {
        var working = participants.ToList();

        if (shuffle)
        {
            var rng = new Random();
            working = working.OrderBy(_ => rng.Next()).ToList();
        }

        var bracketSize = 1;
        while (bracketSize < working.Count)
        {
            bracketSize *= 2;
        }

        while (working.Count < bracketSize)
        {
            working.Add(new Participant
            {
                Id = 0,
                Nickname = "BYE"
            });
        }

        var matches = new List<Match>();
        var round = 1;
        var matchNumber = 1;

        for (int i = 0; i < working.Count; i += 2)
        {
            var p1 = working[i];
            var p2 = working[i + 1];

            var match = new Match
            {
                TournamentId = tournament.Id,
                Participant1Id = p1.Id == 0 ? null : p1.Id,
                Participant2Id = p2.Id == 0 ? null : p2.Id,
                RoundNumber = round,
                MatchNumber = matchNumber++,
                Status = MatchStatus.Await
            };

            if (p1.Id != 0 && p2.Id == 0)
            {
                match.WinnerId = p1.Id;
                match.Score1 = 1;
                match.Score2 = 0;
                match.Status = MatchStatus.Finished;
                match.PlayedAt = DateTime.UtcNow;
            }
            else if (p1.Id == 0 && p2.Id != 0)
            {
                match.WinnerId = p2.Id;
                match.Score1 = 0;
                match.Score2 = 1;
                match.Status = MatchStatus.Finished;
                match.PlayedAt = DateTime.UtcNow;
            }

            matches.Add(match);
        }

        return Task.FromResult(matches);
    }
}
