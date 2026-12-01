namespace aoc_2026.Interfaces;

public interface ISolution
{
    // Return any value (int, long, string...); the runner converts it to a string.
    object RunPartA(string inputData);
    object RunPartB(string inputData);
}
