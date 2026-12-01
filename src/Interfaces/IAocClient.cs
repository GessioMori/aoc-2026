using aoc_2026.AocClient;

namespace aoc_2026.Interfaces;

public interface IAocClient
{
    Task<ClientResponse> GetPuzzleInput(int dayNumber);
}
