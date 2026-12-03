using System.Text;

namespace Util;

public enum AdjacentSelection
{
    Orthogonal,
    Diagonal,
    All
}

public static class MapExtensions
{
    private static readonly (int row, int column)[] AdjacentOffsets =
    [
        (-1, -1),
        (-1, 0),
        (-1, 1),

        (0, -1),
        (0, 1),

        (1, -1),
        (1, 0),
        (1, 1),
    ];

    private static readonly (int row, int column)[] AdjacentOffsetsOrthogonal =
    [
        (-1, 0),
        (0, -1),
        (0, 1),
        (1, 0),
    ];

    private static readonly (int row, int column)[] AdjacentOffsetsDiagonal =
    [
        (-1, -1),
        (-1, 1),
        (1, -1),
        (1, 1),
    ];

    public static char[,] ToMap(this string[] input)
    {
        int rowCount = input.Length;
        int columnCount = input[0].Length;

        char[,] map = new char[rowCount, columnCount];

        for (int row = 0; row < rowCount; row++)
        {
            for (int column = 0; column < columnCount; column++)
            {
                map[row, column] = input[row][column];
            }
        }

        return map;
    }

    public static bool InBounds<T>(this T[,] map, (int row, int column) position)
    {
        return map.InBounds(position.row, position.column);
    }

    public static bool InBounds<T>(this T[,] map, int row, int column)
    {
        int rows = map.GetLength(0);
        int columns = map.GetLength(1);

        // double bound check uses the fact that negative int values are cast to huge positive uints
        return (uint)column < (uint)columns && (uint)row < (uint)rows;
    }

    public static IEnumerable<T> AdjacentValues<T>(this T[,] map, int row, int column, AdjacentSelection selection = AdjacentSelection.All)
    {
        var adjacent = selection switch
        {
            AdjacentSelection.Diagonal => AdjacentOffsetsDiagonal,
            AdjacentSelection.Orthogonal => AdjacentOffsetsOrthogonal,
            AdjacentSelection.All => AdjacentOffsets,
            _ => throw new ArgumentOutOfRangeException(nameof(selection), $"Unknown selection: {selection}")
        };

        return adjacent
            .Select(o => (row: row + o.row, column: column + o.column))
            .Where(p => map.InBounds(p.row, p.column))
            .Select(p => map[p.row, p.column]);
    }

    public static string RenderAsString<T>(this T[,] map)
    {
        StringBuilder sb = new(map.GetLength(1));

        int rows = map.GetLength(0);
        int columns = map.GetLength(1);

        List<string> lines = new(map.GetLength(0));

        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                sb.Append(map[row, column]);
            }
            lines.Add(sb.ToString());
            sb.Clear();
        }

        return string.Join(Environment.NewLine, lines);
    }
}
