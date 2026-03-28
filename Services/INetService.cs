using ArenaPlay.Models;

namespace ArenaPlay.Services;

public interface INetService
{
    Task<List<Match>> GenerateBracketAsync(Tournament tournament, List<Participant> participants, bool shuffle);
}
