using aoc_2026.Classes;

namespace aoc_2026.Interfaces;

public interface IRunner
{
    ExecutionResult Run(ISolution solution, int dayNumber, Part part, string input);
}
