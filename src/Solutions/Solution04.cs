using aoc_2026.SolutionUtils;

namespace aoc_2026.Solutions;

public class Solution04 : ISolution
{
    public object RunPartA(string inputData)
    {
        IEnumerable<char[]> lines = ParsingUtils
            .ParseIntoLines(inputData)
            .Select(l => l.ToCharArray());

        return lines.Aggregate(0, (acc, cur) => acc + GetMinimumNumOfInstructions(cur));
    }

    public object RunPartB(string inputData)
    {
        char[] line = inputData.ReplaceLineEndings("").ToArray();

        return GetMinimumNumOfInstructions(line);
    }

    private static int GetMinimumNumOfInstructions(char[] line)
    {
        for (int currentSize = 1; currentSize <= line.Length; currentSize++)
        {
            char[] currentPart = line[..currentSize];
            bool isPartValid = true;

            for (int currentStatingPosition = currentSize; currentStatingPosition < line.Length; currentStatingPosition += currentSize)
            {
                char[] candidate = currentStatingPosition + currentSize < line.Length ?
                    line[currentStatingPosition..(currentStatingPosition + currentSize)] :
                    line[currentStatingPosition..];

                char[]? resultPart = CompareParts(currentPart, candidate);

                if (resultPart is null)
                {
                    isPartValid = false;
                    break;
                }

                currentPart = resultPart;
            }

            if (!isPartValid) continue;

            return currentPart.Length;
        }

        throw new Exception("There is no valid input");
    }

    private static char[]? CompareParts(char[] mainPart, char[] candidate)
    {
        char[] newPart = mainPart.ToArray();

        for (int i = 0; i < candidate.Length; i++)
        {
            if (candidate[i] == '?') continue;
            if (mainPart[i] == '?') newPart[i] = candidate[i];
            else if (mainPart[i] != candidate[i]) return null;
        }

        return newPart;
    }
}
