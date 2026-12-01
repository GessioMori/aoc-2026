using aoc_2026.Classes;

namespace aoc_2026.Interfaces;

public interface ITestManager
{
    List<TestCase> Parse(int dayNumber);
    int[] GetAvailableTests();
}
