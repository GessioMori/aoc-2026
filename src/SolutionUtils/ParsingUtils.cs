namespace aoc_2026.SolutionUtils;

public static class ParsingUtils
{
    private static readonly string[] newLineSeparators = ["\r\n", "\n", "\r"];

    public static string[] ParseIntoLines(string input)
    {
        return input.Split(newLineSeparators, StringSplitOptions.RemoveEmptyEntries);
    }
}