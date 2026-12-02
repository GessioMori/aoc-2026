namespace aoc_2026.Solutions;

public class Solution02 : ISolution
{
    private readonly Dictionary<char, int> Positions = new() {
        { 'r', 0 },
        { 'o', 1 },
        { 'y', 2 },
        { 'g', 3 },
        { 'b', 4 },
        { 'v', 5 }};

    public object RunPartA(string inputData)
    {
        int[] program = ConvertProgramToHexacimalFormat(inputData);

        long current = 0L;
        long hexacimal = 0L;

        foreach (int command in program)
        {
            if (command <= current)
            {
                hexacimal++;
            }

            current = command;
        }

        return hexacimal * 6 + current;
    }

    public object RunPartB(string inputData)
    {
        int[] program = ConvertProgramToHexacimalFormat(inputData);
        Dictionary<int, int> numOfInstructions = CountInstructions(program);

        int current = 0;
        long count = 0L;

        while (numOfInstructions.Any(kvp => kvp.Value != 0))
        {
            count += 6 * numOfInstructions[current];
            numOfInstructions[current] = 0;

            KeyValuePair<int, int>[] nextCandidates = numOfInstructions
                .Where(kvp => kvp.Value != 0)
                .ToArray();

            if (nextCandidates.Count() == 0) continue;

            int next = nextCandidates.Max(kvp => kvp.Key);

            if (current < next)
            {
                count += next - current;
            }
            else
            {
                count += 6 + next - current;
            }

            current = next;
            numOfInstructions[current]--;
        }

        return count;
    }

    private int[] ConvertProgramToHexacimalFormat(string input)
    {
        return input.ToCharArray()
            .Select(c => Positions[c])
            .ToArray();
    }

    private static Dictionary<int, int> CountInstructions(int[] program)
    {
        return program.CountBy(i => i)
            .ToDictionary();
    }
}
