using aoc_2026.SolutionUtils;

namespace aoc_2026.Solutions;

public class Solution03 : ISolution
{
    private static readonly char TreeChar = '#';
    public object RunPartA(string inputData)
    {
        return CountSquares(inputData, false);
    }

    public object RunPartB(string inputData)
    {
        return CountSquares(inputData, true);
    }

    private static long CountSquares(string input, bool allowRotated)
    {
        Matrix<char> map = Matrix.Parse(input);
        List<Vec2> trees = map.FindAll(TreeChar).ToList();
        long count = 0;

        foreach (Vec2 a in trees)
        {
            foreach (Vec2 b in trees)
            {
                Vec2 side = b - a;
                if (side.X <= 0 || side.Y < 0) continue;
                if (!allowRotated && side.Y != 0) continue;

                Vec2 across = side.RotateRight();
                if (map.At(a + across) == TreeChar && map.At(b + across) == TreeChar) count++;
            }
        }

        return count;
    }
}
