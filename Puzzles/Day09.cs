using Util;
using static Util.InputReader;

namespace Puzzles;

// --- Day 09: Peaceful Parlor ---
public class Day09
{
    private enum TraceResult
    {
        Blocked,
        OpenTrace,
        Damaged
    }

    private static TraceResult Trace(char[,] map, Position position, Heading heading)
    {
        if (!map.TryGet(position.Move(heading), out char item))
        {
            return TraceResult.Blocked;
        }

        if (item == '.')
        {
            return TraceResult.Damaged;
        }

        bool openTrace = (heading, item) switch
        {
            (Heading.Up, '|') => true,
            (Heading.Up, 'F') => true,
            (Heading.Up, '7') => true,
            (Heading.Right, '-') => true,
            (Heading.Right, '7') => true,
            (Heading.Right, 'J') => true,
            (Heading.Down, '|') => true,
            (Heading.Down, 'L') => true,
            (Heading.Down, 'J') => true,
            (Heading.Left, '-') => true,
            (Heading.Left, 'F') => true,
            (Heading.Left, 'L') => true,
            _ => false
        };

        return openTrace ? TraceResult.OpenTrace : TraceResult.Blocked;
    }

    private static long PartPrintTime(char part) => part switch
    {
        '|' => 2,
        '-' => 3,
        'F' => 5,
        '7' => 7,
        'L' => 11,
        'J' => 13,
        _ => throw new ArgumentOutOfRangeException($"Unknown print time for part: {part}")
    };

    private static bool TryRepair(char[,] map, Position position, out char part)
    {
        var where = map[position.Row, position.Column];

        part = 'X';

        if (where != '.')
        {
            return false;
        }

        // ...#..
        // ......
        // F...F.
        // L..7..
        // ......
        // ...#..

        TraceResult up = Trace(map, position, Heading.Up);
        TraceResult right = Trace(map, position, Heading.Right);
        TraceResult down = Trace(map, position, Heading.Down);
        TraceResult left = Trace(map, position, Heading.Left);

        const TraceResult Blocked = TraceResult.Blocked;
        const TraceResult Open = TraceResult.OpenTrace;
        const TraceResult Damaged = TraceResult.Damaged;

        char repairPart = (up, right, down, left) switch
        {
            (Open, _, Open, _) => '|',
            (_, Open, _, Open) => '-',
            (Open, Open, _, _) => 'L',
            (_, Open, Open, _) => 'F',
            (_, _, Open, Open) => '7',
            (Open, _, _, Open) => 'J',
            (Open or Damaged, Blocked, Open or Damaged, Blocked) => '|',
            (Blocked, Open or Damaged, Blocked, Open or Damaged) => '-',
            (Blocked, Damaged or Open, Damaged or Open, Blocked) => 'F',
            (Blocked, Blocked, Damaged or Open, Damaged or Open) => '7',
            (Damaged or Open, Blocked, Blocked, Damaged or Open) => 'J',
            (Damaged or Open, Damaged or Open, Blocked, Blocked) => 'L',
            _ => 'X'
        };

        if (repairPart != 'X')
        {
            part = repairPart;
            return true;
        }

        return false;
    }

    private static long PositionFactor(Position position)
    {
        return 1 + position.Row + position.Column * 1000;
    }

    private static long PrintTime(char[,] map)
    {
        long printTime = 0;
        for (int row = 0; row < map.GetLength(0); row++)
        {
            for (int column = 0; column < map.GetLength(1); column++)
            {
                char part = map[row, column];

                if (part != '.' && part != '#')
                {
                    long partPrintTime = PartPrintTime(part);

                    printTime += partPrintTime * PositionFactor(new(row, column));
                }
            }

        }

        return printTime;
    }

    private static long Problem1(string[] input)
    {
        char[,] map = input.ToMap();

        bool updated = true;

        while (updated)
        {
            updated = false;
            for (int row = 0; row < map.GetLength(0); row++)
            {
                for (int column = 0; column < map.GetLength(1); column++)
                {
                    if (row == 1 && column == 18)
                    {
                        string t = "test";
                    }
                    if (TryRepair(map, new(row, column), out char repairPart))
                    {
                        map[row, column] = repairPart;
                        updated = true;
                    }
                }
            }
        }

        var s = map.RenderAsString();

        return PrintTime(map);
    }

    private static int Problem2(string[] input)
    {
        return 0;
    }

    [Fact]
    public void FirstStarTest()
    {
        var input = ReadLineInput();

        // 8001818878 That's not the right answer; your answer is too high.
        Assert.Equal(-1, Problem1(input));
    }

    [Fact]
    public void SecondStarTest()
    {
        var input = ReadLineInput();

        Assert.Equal(-1, Problem2(input));
    }

    [Fact]
    [Trait("Category", "Example")]
    public void FirstStarExample()
    {
        var exampleInput = ReadExampleLineInput("Example");

        Assert.Equal(1853455, Problem1(exampleInput));
    }

    [Fact]
    [Trait("Category", "Example")]
    public void FirstStarExample2()
    {
        var exampleInput = ReadExampleLineInput("Example2");

        Assert.Equal(1853455, Problem1(exampleInput));
    }

    [Fact]
    [Trait("Category", "Example")]
    public void SecondStarExample()
    {
        var exampleInput = ReadExampleLineInput("Example");

        Assert.Equal(-1, Problem2(exampleInput));
    }

    [Fact]
    [Trait("Category", "Example")]
    public void PrintTimeTest1()
    {
        var exampleInput = ReadExampleLineInput("PrintTimeTest1");

        char[,] map = exampleInput.ToMap();

        Assert.Equal(50104, PrintTime(map));
    }

    [Fact]
    [Trait("Category", "Example")]
    public void PrintTimeTest2()
    {
        var exampleInput = ReadExampleLineInput("PrintTimeTest2");

        char[,] map = exampleInput.ToMap();

        Assert.Equal(1853455, PrintTime(map));
    }

    [Fact]
    [Trait("Category", "Example")]
    public void TryRepairTest1()
    {
        var exampleInput = ReadExampleLineInput("Example");

        char[,] map = exampleInput.ToMap();

        bool repaired = TryRepair(map, new(0,0), out char part);

        Assert.True(repaired);

        Assert.Equal('F', part);
    }
}
