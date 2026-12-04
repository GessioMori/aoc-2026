namespace aoc_2026;

public static class Consts
{
    public const int year = 2026;
    public const string baseUri = "https://adventofcode.com";
    // Test number meaning "every test of the day" (real test numbers start at 1).
    public const int allTests = 0;
}

public enum Mode
{
    Repeat,
    Run,
    Test,
    Init,
    Check,
    Exit
}

public enum Part
{
    A,
    B
}

public enum ClientResponseType
{
    Success,
    Failure,
}

public enum LogSeverity
{
    Log,
    Error,
    Runner,
    Other
}
