using System.Text;

namespace aoc_2026.SolutionUtils;

public static class Matrix
{
    // One cell per character: Matrix.Parse(input) gives a Matrix<char>.
    public static Matrix<char> Parse(string input)
    {
        return Parse(input, c => c);
    }

    // With a converter, e.g. digits: Matrix.Parse(input, c => c - '0') gives a Matrix<int>.
    public static Matrix<T> Parse<T>(string input, Func<char, T> convert) where T : struct
    {
        string[] lines = ParsingUtils.ParseIntoLines(input);

        if (lines.Length == 0)
        {
            throw new FormatException("Matrix input is empty.");
        }

        int width = lines[0].Length;
        Matrix<T> matrix = new(width, lines.Length);

        for (int y = 0; y < lines.Length; y++)
        {
            if (lines[y].Length != width)
            {
                throw new FormatException($"Matrix line {y} has length {lines[y].Length}, expected {width}.");
            }

            for (int x = 0; x < width; x++)
            {
                matrix[x, y] = convert(lines[y][x]);
            }
        }

        return matrix;
    }
}

// Rectangular grid. Coordinates follow Vec2: X = column, Y = row (grows down), (0, 0) is the top-left.
// T is a value type (char, int, bool...) so At() can return null when out of bounds.
public class Matrix<T> where T : struct
{
    private readonly T[,] cells; // indexed [y, x]

    public int Width { get; }
    public int Height { get; }

    public Matrix(int width, int height, T fill = default)
    {
        Width = width;
        Height = height;
        cells = new T[height, width];

        if (!EqualityComparer<T>.Default.Equals(fill, default))
        {
            foreach (Vec2 p in Positions())
            {
                this[p] = fill;
            }
        }
    }

    // Throws when out of bounds; use At() to read safely.
    public T this[int x, int y]
    {
        get => cells[y, x];
        set => cells[y, x] = value;
    }

    public T this[Vec2 p]
    {
        get => cells[p.Y, p.X];
        set => cells[p.Y, p.X] = value;
    }

    // The value at the position, or null when it is outside the matrix.
    // e.g. matrix.At(pos + Vec2.Up * 2) == '#'
    public T? At(Vec2 p)
    {
        return InBounds(p) ? cells[p.Y, p.X] : null;
    }

    public T? At(int x, int y)
    {
        return At(new Vec2(x, y));
    }

    public bool InBounds(Vec2 p)
    {
        return p.X >= 0 && p.X < Width && p.Y >= 0 && p.Y < Height;
    }

    public bool InBounds(int x, int y)
    {
        return InBounds(new Vec2(x, y));
    }

    // Every position, row by row from the top-left.
    public IEnumerable<Vec2> Positions()
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                yield return new Vec2(x, y);
            }
        }
    }

    public IEnumerable<Vec2> FindAll(T value)
    {
        return FindAll(v => EqualityComparer<T>.Default.Equals(v, value));
    }

    public IEnumerable<Vec2> FindAll(Func<T, bool> predicate)
    {
        return Positions().Where(p => predicate(this[p]));
    }

    // In-bounds neighbors of p: the 4 orthogonal ones, or all 8 with diagonals.
    public IEnumerable<Vec2> Neighbors(Vec2 p, bool includeDiagonals = false)
    {
        return Neighbors(p, includeDiagonals ? Vec2.All : Vec2.Orthogonal);
    }

    public IEnumerable<Vec2> Neighbors(Vec2 p, IEnumerable<Vec2> directions)
    {
        return directions.Select(d => p + d).Where(InBounds);
    }

    // start + step, start + 2*step, ... while inside the matrix (start itself is not included).
    public IEnumerable<Vec2> Walk(Vec2 start, Vec2 step)
    {
        if (step == Vec2.Zero)
        {
            throw new ArgumentException("Step must not be zero.", nameof(step));
        }

        for (Vec2 p = start + step; InBounds(p); p += step)
        {
            yield return p;
        }
    }

    public IEnumerable<T> Row(int y)
    {
        for (int x = 0; x < Width; x++)
        {
            yield return cells[y, x];
        }
    }

    public IEnumerable<T> Column(int x)
    {
        for (int y = 0; y < Height; y++)
        {
            yield return cells[y, x];
        }
    }

    public Matrix<T> Clone()
    {
        Matrix<T> copy = new(Width, Height);
        Array.Copy(cells, copy.cells, cells.Length);
        return copy;
    }

    // Same grid with each cell converted, e.g. matrix.Map(c => c == '#').
    public Matrix<TOut> Map<TOut>(Func<T, TOut> convert) where TOut : struct
    {
        Matrix<TOut> result = new(Width, Height);

        foreach (Vec2 p in Positions())
        {
            result[p] = convert(this[p]);
        }

        return result;
    }

    // One line per row, for printing while debugging.
    public override string ToString()
    {
        StringBuilder sb = new();

        for (int y = 0; y < Height; y++)
        {
            sb.AppendLine(string.Concat(Row(y)));
        }

        return sb.ToString();
    }
}
