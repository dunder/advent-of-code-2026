using Util;
using static Util.InputReader;

namespace Puzzles;

// --- Day 07: Lava Flows ---
public class Day07
{

    private static Dictionary<string, Position> positions = [];
    private static Dictionary<string, List<(string, Position)>> distances = [];
    private static Dictionary<string, List<(string a, string b)>> between = [];
    private static HashSet<string> allLocations = [];

    private static Dictionary<string, Position> ReadLocations(string[] input)
    {
        foreach (var instruction in input)
        {
            var parts = instruction.Split(" ");

            if (parts[2] == "at")
            {
                var coordinates = parts[3].Split(",").Select(int.Parse).ToArray();
                positions.Add(parts[0], new Position(coordinates[0], coordinates[1]));
                allLocations.Add(parts[0]);
            }
            else if (parts[3] == "from")
            {
                var coordinates = parts[2].Split(",").Select(int.Parse).ToArray();
                var from = parts[0];
                var to = parts[4];
                var distance = new Position(coordinates[0], coordinates[1]);

                if (!distances.ContainsKey(from))
                {
                    distances.Add(from, []);
                }

                distances[from].Add((to, distance));

                allLocations.Add(from);
                allLocations.Add(to);
            }
            else if (parts[2] == "between")
            {
                var x = parts[0];
                var a = parts[3];
                var b = parts[5];

                if (!between.ContainsKey(x))
                {
                    between.Add(x, []);
                }

                between[x].Add((a, b));

                allLocations.Add(x);
                allLocations.Add(a);
                allLocations.Add(b);
            }
        }

        return positions;
    }

    private static Position HalfWay(Position x, Position y)
    {
        int rowMin = Math.Min(x.Row, y.Row);
        int rowMax = Math.Max(x.Row, y.Row);

        int colummMin = Math.Min(x.Column, y.Column);
        int columnMax = Math.Max(x.Column, y.Column);

        return new Position(rowMin + (rowMax - rowMin) / 2, colummMin + (columnMax - colummMin) / 2);
    }

    private static Position? Find(string location)
    {
        if (positions.TryGetValue(location, out Position position))
        {
            return position;
        }

        if (between.ContainsKey(location))
        {
            List<(string a, string b)> pairs = between[location];

            foreach ((string a, string b) in pairs)
            {
                Position? ap = Find(a);
                Position? bp = Find(b);

                if (ap is not null && bp is not null)
                {
                    var p = HalfWay(ap.Value, bp.Value);
                    positions.Add(location, p);
                    return p;
                }
            }
        }

        if (distances.ContainsKey(location))
        {
            List<(string to, Position d)> pairs = distances[location];

            foreach ((string to, Position d) in pairs)
            {
                Position? toPosition = Find(to);
                if (toPosition is not null)
                {
                    Position p = toPosition.Value + d;
                    positions.Add(location, p);
                    if (!positions.ContainsKey(to))
                    {
                        positions.Add(to, -p);
                    }
                    return p;
                }
            }
        }

        return null;
    }


    private static Position? Find2(string location)
    {
        if (positions.TryGetValue(location, out Position position))
        {
            return position;
        }

        if (between.ContainsKey(location))
        {
            List<(string a, string b)> pairs = between[location];

            foreach ((string a, string b) in pairs)
            {
                Position? ap = Find2(a);
                Position? bp = Find2(b);

                if (ap is not null && bp is not null)
                {
                    var p = HalfWay(ap.Value, bp.Value);
                    positions.Add(location, p);
                    return p;
                }
            }
        }

        if (distances.ContainsKey(location))
        {
            List<(string to, Position d)> pairs = distances[location];

            foreach ((string to, Position d) in pairs)
            {
                Position? toPosition = Find2(to);
                if (toPosition is not null)
                {
                    Position p = toPosition.Value + d;
                    positions.Add(location, p);
                    if (!positions.ContainsKey(to))
                    {
                        positions.Add(to, -p);
                    }
                    return p;
                }
            }
        }

        return null;
    }

    private static string Problem1(string[] input)
    {
        ReadLocations(input);

        var position = Find("SHOVEL").Value;

        return position.ToAnswer();
    }

    private static string Problem2(string[] input)
    {
        ReadLocations(input);

        var shovel = "SHOVEL";
        var position = Find(shovel).Value;

        HashSet<string> started = ["SHOVEL"];

        position = Find("X").Value;

        return position.ToAnswer();
    }

    [Fact]
    public void FirstStarTest()
    {
        var input = ReadLineInput();

        Assert.Equal("16372,16681", Problem1(input));
    }

    [Fact]
    public void SecondStarTest()
    {
        var input = ReadLineInput();

        Assert.Equal("", Problem2(input));
    }

    [Fact]
    [Trait("Category", "Example")]
    public void FirstStarExample()
    {
        var exampleInput = ReadExampleLineInput("Example");

        Assert.Equal("10185,13797", Problem1(exampleInput));
    }

    [Fact]
    [Trait("Category", "Example")]
    public void SecondStarExample()
    {
        var exampleInput = ReadExampleLineInput("Example");

        Assert.Equal("", Problem2(exampleInput));
    }
}
