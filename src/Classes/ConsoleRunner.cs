using aoc_2026.Interfaces;
using System.Diagnostics;
using System.Globalization;

namespace aoc_2026.Classes;

public class ConsoleRunner : IRunner
{
    public ExecutionResult Run(ISolution solution, int dayNumber, Part part, string input)
    {
        try
        {
            Stopwatch sw = Stopwatch.StartNew();
            object answer = part == Part.A ? solution.RunPartA(input) : solution.RunPartB(input);
            sw.Stop();

            string result = Convert.ToString(answer, CultureInfo.InvariantCulture) ?? string.Empty;

            return new()
            {
                Result = result,
                ResultType = ExecutionResultType.Success,
                ElapsedTimeInMs = sw.ElapsedMilliseconds,
            };
        }
        catch (Exception ex)
        {
            return new()
            {
                Result = ex.Message,
                ResultType = ExecutionResultType.Failure,
            };
        }
    }
}
