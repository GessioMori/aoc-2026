using aoc_2026.SolutionUtils;

namespace aoc_2026.Solutions;

public class Solution01 : ISolution
{
    public object RunPartA(string inputData)
    {
        return MultiplyTopThree(inputData, mostCommon: true);
    }

    public object RunPartB(string inputData)
    {
        return MultiplyTopThree(inputData, mostCommon: false);
    }

    private static long MultiplyTopThree(string inputData, bool mostCommon)
    {
        IEnumerable<KeyValuePair<long, int>> counts = ParsingUtils.ParseIntoLines(inputData)
            .Select(long.Parse)
            .CountBy(id => id);

        IEnumerable<KeyValuePair<long, int>> ordered = mostCommon
            ? counts.OrderByDescending(c => c.Value)
            : counts.OrderBy(c => c.Value);

        return ordered
            .Take(3)
            .Aggregate(1L, (product, c) => product * c.Key);
    }
}
