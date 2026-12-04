namespace aoc_2026.SolutionUtils;

// 2D integer vector, used both as a position and as a direction.
// Grid convention (same as Matrix): X = column, grows right; Y = row, grows DOWN.
// So Up is (0, -1) and (0, 0) is the top-left corner.
public readonly record struct Vec2(int X, int Y)
{
    public static readonly Vec2 Zero = new(0, 0);

    public static readonly Vec2 Up = new(0, -1);
    public static readonly Vec2 Down = new(0, 1);
    public static readonly Vec2 Left = new(-1, 0);
    public static readonly Vec2 Right = new(1, 0);

    public static readonly Vec2 UpLeft = new(-1, -1);
    public static readonly Vec2 UpRight = new(1, -1);
    public static readonly Vec2 DownLeft = new(-1, 1);
    public static readonly Vec2 DownRight = new(1, 1);

    // Clockwise, starting from Up.
    public static readonly IReadOnlyList<Vec2> Orthogonal = [Up, Right, Down, Left];
    public static readonly IReadOnlyList<Vec2> Diagonal = [UpRight, DownRight, DownLeft, UpLeft];
    public static readonly IReadOnlyList<Vec2> All = [Up, UpRight, Right, DownRight, Down, DownLeft, Left, UpLeft];

    public static Vec2 operator +(Vec2 a, Vec2 b) => new(a.X + b.X, a.Y + b.Y);
    public static Vec2 operator -(Vec2 a, Vec2 b) => new(a.X - b.X, a.Y - b.Y);
    public static Vec2 operator -(Vec2 v) => new(-v.X, -v.Y);
    public static Vec2 operator *(Vec2 v, int k) => new(v.X * k, v.Y * k);
    public static Vec2 operator *(int k, Vec2 v) => new(v.X * k, v.Y * k);

    // (X, Y) -> (Y, X)
    public Vec2 Swap() => new(Y, X);

    // Multiply only one component (ScaleX(-1) mirrors horizontally).
    public Vec2 ScaleX(int k) => new(X * k, Y);
    public Vec2 ScaleY(int k) => new(X, Y * k);
    public Vec2 Scale(int kx, int ky) => new(X * kx, Y * ky);

    // Component-wise product.
    public Vec2 Scale(Vec2 k) => new(X * k.X, Y * k.Y);

    public Vec2 WithX(int x) => new(x, Y);
    public Vec2 WithY(int y) => new(X, y);

    // 90° turns as seen on screen (Y down): Up.RotateRight() == Right.
    public Vec2 RotateRight() => new(-Y, X);
    public Vec2 RotateLeft() => new(Y, -X);

    // Each component reduced to -1, 0 or 1: the unit step towards this vector.
    public Vec2 Sign() => new(Math.Sign(X), Math.Sign(Y));

    public int ManhattanLength => Math.Abs(X) + Math.Abs(Y);
    public int ChebyshevLength => Math.Max(Math.Abs(X), Math.Abs(Y));

    public int ManhattanDistance(Vec2 other) => (this - other).ManhattanLength;
    public int ChebyshevDistance(Vec2 other) => (this - other).ChebyshevLength;

    public override string ToString() => $"({X}, {Y})";
}
