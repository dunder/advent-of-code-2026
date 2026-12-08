namespace Util;

public readonly record struct Position(int Row, int Column)
{
    public static Position operator +(Position a, Position b) => new (a.Row + b.Row, a.Column + b.Column);
    public static Position operator -(Position a, Position b) => new (a.Row - b.Row, a.Column - b.Column);
    public static Position operator *(Position a, int factor) => new (a.Row * factor, a.Column * factor);
    public static Position operator -(Position a) => new (-a.Row, -a.Column);
    public string ToAnswer() => $"{Row},{Column}";
}
