using aoc_2026.Interfaces;

namespace aoc_2026.Classes;

public class TestManager : ITestManager
{
    private readonly ILogger logger;
    private readonly int[] availableTests;
    private static readonly string[] keywords = ["TestNumber=", "AnswerA=", "AnswerB=", "Input="];

    public TestManager(ILogger logger)
    {
        this.logger = logger;
        this.availableTests = this.LoadAvailableTests();
    }

    public int[] GetAvailableTests()
    {
        return this.availableTests;
    }

    public List<TestCase> Parse(int dayNumber)
    {
        List<TestCase> testCases = [];
        string[] lines = this.ReadTestFile(dayNumber);
        TestCase currentTest = new();
        string currentKey = string.Empty;
        bool isReadingInput = false;

        foreach (string line in lines)
        {
            if (line.Trim() == "================================")
            {
                this.AddIfValid(testCases, currentTest);
                currentTest = new TestCase();
                currentKey = string.Empty;
                isReadingInput = false;
                continue;
            }

            if (keywords.Any(line.Contains))
            {
                string[] parts = line.Split('=', 2);
                currentKey = parts[0].Trim();

                if (currentKey == "Input")
                {
                    isReadingInput = true;
                    currentTest.Input = string.Empty;
                }
                else
                {
                    isReadingInput = false;
                }
            }
            else
            {
                if (isReadingInput)
                {
                    if (line != "[Empty]")
                    {
                        if (!string.IsNullOrEmpty(currentTest.Input))
                        {
                            // AoC inputs use '\n', so tests do too.
                            currentTest.Input += "\n";
                        }
                        currentTest.Input += line;
                    }
                }
                else
                {
                    switch (currentKey)
                    {
                        case "TestNumber":
                            currentTest.TestNumber = int.TryParse(line, out int number) ? number : 0;
                            break;
                        case "AnswerA":
                            currentTest.AnswerA = line == "[Empty]" ? null : line;
                            break;
                        case "AnswerB":
                            currentTest.AnswerB = line == "[Empty]" ? null : line;
                            break;
                    }
                }
            }
        }

        this.AddIfValid(testCases, currentTest);

        return testCases;
    }

    private void AddIfValid(List<TestCase> testCases, TestCase testCase)
    {
        if (testCase.TestNumber == 0)
        {
            return;
        }

        if (IsValidTestCase(testCase))
        {
            testCase.Input = testCase.Input.TrimEnd();
            testCases.Add(testCase);
        }
        else
        {
            this.logger.Log($"Test #{testCase.TestNumber} is invalid.", LogSeverity.Error);
        }
    }

    private string[] ReadTestFile(int dayNumber)
    {
        string? basePath = FileUtils.FindProjectFolder();

        if (string.IsNullOrEmpty(basePath))
        {
            this.logger.Log("Tests folder not found", LogSeverity.Error);
            return [];
        }

        string filePath = Path.Combine(basePath, "Tests", $"test-{dayNumber.ToString().PadLeft(2, '0')}.txt");

        if (!File.Exists(filePath))
        {
            this.logger.Log("Test file not found", LogSeverity.Error);
            return [];
        }

        return File.ReadAllLines(filePath);
    }

    private static bool IsValidTestCase(TestCase testCase)
    {
        return !string.IsNullOrWhiteSpace(testCase.Input) &&
               (!string.IsNullOrWhiteSpace(testCase.AnswerA) || !string.IsNullOrWhiteSpace(testCase.AnswerB));
    }

    private int[] LoadAvailableTests()
    {
        string? basePath = FileUtils.FindProjectFolder();

        if (string.IsNullOrEmpty(basePath))
        {
            this.logger.Log("Tests folder not found", LogSeverity.Error);
            return [];
        }

        string testsPath = Path.Combine(basePath, "Tests");

        Directory.CreateDirectory(testsPath);

        return new DirectoryInfo(Path.Combine(testsPath))
            .GetFiles("*.txt")
            .Select(file => int.TryParse(Path.GetFileNameWithoutExtension(file.Name).Replace("test-", ""), out int day) ? day : 0)
            .Where(day => day > 0)
            .OrderByDescending(x => x)
            .ToArray();
    }
}
