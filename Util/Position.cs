namespace Util;

public readonly record struct Position(int Row, int Column)
{
    public static readonly Position DeltaUp = new(-1, 0);
    public  static readonly Position DeltaRight = new(0, 1);
    public static readonly Position DeltaDown = new(1, 0);
    public static readonly Position DeltaLeft = new(0, -1);

    public static Position operator +(Position a, Position b) => new (a.Row + b.Row, a.Column + b.Column);
    public static Position operator -(Position a, Position b) => new (a.Row - b.Row, a.Column - b.Column);
    public static Position operator *(Position a, int factor) => new (a.Row * factor, a.Column * factor);
    public static Position operator -(Position a) => new (-a.Row, -a.Column);

    public string ToAnswer() => $"{Row},{Column}";

    public Position Up(int distance = 1) => this + DeltaUp * distance;
    public Position Right(int distance = 1) => this + DeltaRight * distance;
    public Position Down(int distance = 1) => this + DeltaDown * distance;
    public Position Left(int distance = 1) => this + DeltaLeft * distance;

    public Position Move(Heading heading, int distance = 1) => heading switch
    {
        Heading.Up => Up(distance),
        Heading.Right => Right(distance),
        Heading.Down => Down(distance),
        Heading.Left => Left(distance),
        _ => throw new ArgumentOutOfRangeException("Unknown heading: {heading}")
    };

    public int ManhattanTo(Position other) =>
        Math.Abs(Row - other.Row) +
        Math.Abs(Column - other.Column);
}
