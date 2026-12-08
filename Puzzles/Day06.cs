using System.Text;
using Util;
using static Util.InputReader;

namespace Puzzles;

// --- Day 06: Obscured Airfield ---
public class Day06
{
    private static Dictionary<int, List<int>> connections = [];
    private static Dictionary<int, Position> positions = [];
    private static Dictionary<Position, int> positionLookup = [];

    public Day06()
    {
        connections = [];
        positions = [];
        positionLookup = [];
    }

    private static void LoadConnections(string[] input)
    {
        connections = [];

        foreach (var line in input)
        {
            var parts = line.Split("-");
            int from = int.Parse(parts[0]);
            var tos = parts[1].Split(",").Select(int.Parse);
            foreach(int to in tos)
            {
                if (!connections.ContainsKey(from))
                {
                    connections.Add(from, []);
                }

                if (!connections.ContainsKey(to))
                {
                    connections.Add(to, []);
                }

                connections[from].Add(to);
                connections[to].Add(from);
            }
        }
    }

    // 801  -  261  -  1628 -  1114 -
    //  |       |       |       |
    // 321  -  330  -  309  -  1399 -
    //  |       |       |       |
    // 1056 -  181  -  458  -  611  -
    //  |       |       |       |
    // 942  -  1084 -  1492 -  271  -
    //  |       |       |       |
    //




    /// <summary>
    /// Flip the coordinate stystem horizontally means the column index is inverted,
    /// the last column becomes the first and vice versa.
    /// </summary>
    /// <param name="coordinates">The current coordinate system</param>
    /// <returns></returns>
    private static Dictionary<int, Position> FlipHorizontal(Dictionary<int, Position> coordinates)
    {
        var maxRow = coordinates.Values.Max(v => v.Row);
        var maxColumn = coordinates.Values.Max(v => v.Column);

        return coordinates
            .Select(kvp =>
                (
                    kvp.Key,
                    new Position(kvp.Value.Row, maxColumn - kvp.Value.Column)
                )
            ).ToDictionary();
    }

    /// <summary>
    /// Rotate the coordinate system clockwise means a rows turns into a columns
    /// and columns into rows. The first row becomes the last column and the last
    /// row becomes the first column.
    /// </summary>
    /// <param name="coordinates">The current coordinate system</param>
    /// <returns></returns>
    private static Dictionary<int, Position> RotateClockwise(Dictionary<int, Position> coordinates)
    {
        var maxRow = coordinates.Values.Max(v => v.Row);
        var maxColumn = coordinates.Values.Max(v => v.Column);

        return coordinates
            .Select(kvp =>
                (
                    kvp.Key,
                    new Position(kvp.Value.Column, maxRow - kvp.Value.Row)
                )
            ).ToDictionary();
    }

    private static bool TryFit(Dictionary<int, Position> coordinates, out string result, bool example = false)
    {
        result = "N/A";

        var c1 = new Position(47, 30);
        var c2 = new Position(29, 59);
        var c3 = new Position(56, 35);

        Position check = coordinates[example ? 7 : 2026];

        if (example)
        {
            c1 = new Position(11, 20);
            c2 = new Position(10, 22);
            c3 = new Position(12, 20);
        }

        var a1 = coordinates[1];
        var a2 = coordinates[2];
        var a3 = coordinates[3];

        if (a1 == c1 && a2 == c2 && a3 == c3)
        {
            result = check.ToAnswer();
            return true;
        }

        return false;
    }

    private static void Print(Dictionary<int, List<int>> connections, Dictionary<int, Position> coordinates, int index)
    {
        int max = coordinates.Values.Max(v => v.Row);

        Dictionary<Position, int> lookoup = coordinates.Select(kvp => (kvp.Value, kvp.Key)).ToDictionary();

        List<string> lines = [];
        StringBuilder line1 = new StringBuilder();
        StringBuilder line2 = new StringBuilder();
        StringBuilder line3 = new StringBuilder();

        for (int row = 0; row <= max; row++)
        {
            for (int column = 0; column <= max; column++)
            {

                // int id = lookoup[new Position(row, column)];
                int id = 0;
                List<int> cs = [];
                if (lookoup.TryGetValue(new Position(row, column), out int value))
                {
                    id = value;
                    cs = connections[id];
                }

                line1.Append($"{id, -20} ");
                string coord = $"{row},{column}";
                line2.Append($"{coord, -20} ");
                line3.Append($"{string.Join(",", cs), -20} ");
            }

            lines.Add(line1.ToString());
            lines.Add(line2.ToString());
            lines.Add(line3.ToString());

            line1.Clear();
            line2.Clear();
            line3.Clear();
        }

        File.WriteAllLines(@$"C:\temp\aoc\output{index}.txt", lines);
    }

    private static bool InLayer(Position min, Position max, Position test)
    {
        return test.Row == min.Row || test.Row == max.Row || test.Column == min.Column || test.Column == max.Column;
    }

    private static int Untangle()
    {
        var corners = connections.Where(kvp => kvp.Value.Count == 2);

        var start = corners.First().Key;

        var lightCount = connections.Keys.Count;
        int squareDimension = (int)Math.Sqrt(lightCount);

        Position startPosition = new(0,0);

        List<Position> directions = [new (0, 1), new (1, 0), new (0, -1), new (-1, 0)];

        int currentDirection = 0;

        Position minPosition = startPosition;
        Position maxPosition = new(squareDimension - 1, squareDimension - 1);

        HashSet<int> visited = [start];

        Position currentPosition = startPosition;
        int currentLight = start;

        positions.Add(start, startPosition);
        positionLookup.Add(startPosition, start);

        int Anchor()
        {
            return currentDirection switch
            {
                0 => positionLookup[currentPosition + new Position(-1, 0)],
                1 => positionLookup[currentPosition + new Position(0, 1)],
                2 => positionLookup[currentPosition + new Position(1, 0)],
                3 => positionLookup[currentPosition + new Position(0, -1)],
                _ => throw new ArgumentOutOfRangeException($"Invalid direction: {currentDirection}")
            };
        }

        int laps = 0;
        int stepCounter = 0;

        Dictionary<int, List<int>> reducedConnections = connections
            .Select(kvp => (kvp.Key, new List<int>(kvp.Value)))
            .ToDictionary();

        void Disconnect()
        {
            foreach (var light in visited.Where(reducedConnections.ContainsKey))
            {
                var connected = reducedConnections[light];

                foreach (var c in connected)
                {
                    reducedConnections[c].Remove(light);
                }

                reducedConnections.Remove(light);
            }
        }

        do
        {
            if (minPosition == maxPosition)
            {
                // we have reached the center, return the center light
                return currentLight;
            }

            int dimension = squareDimension - 2 * laps;
            bool fullLap = currentPosition == new Position(minPosition.Row + 1, minPosition.Column);
            if (fullLap)
            {
                // We have made a round trip back, find the next inner corner and
                // continue from there
                currentLight = connections[currentLight].Single(c => !visited.Contains(c));
                start = currentLight;

                minPosition += new Position(1,1);
                maxPosition -= new Position(1,1);
                currentDirection = 0;
                stepCounter = 1;
                laps++;
                Disconnect();
                currentPosition = minPosition;
                positions.Add(start, currentPosition);
                positionLookup.Add(currentPosition, start);
                visited.Add(start);
                // visited = [start];
                continue;
            }

            List<int> connected = reducedConnections[currentLight];
            List<int> nextCandidates = connected
                .Where(c => !visited.Contains(c))
                .Where(c => reducedConnections[c].Count < 4).ToList();

            // 801  -  261  -  1628 -  1114 -
            //  |       |       |       |
            // 321  -  330  -  181  -  1084 -
            //  |       |       |       |
            // 1056 -  309  -  458  -  611  -
            //  |       |       |       |
            // 942  -  1399 -  1492 -  271  -
            //  |       |       |       |
            //

            currentPosition += directions[currentDirection];

            bool turn = currentPosition switch
            {
                (var r, var c) when r == minPosition.Row && c == maxPosition.Column => true,
                (var r, var c) when r == maxPosition.Row && c == maxPosition.Column => true,
                (var r, var c) when r == maxPosition.Row && c == minPosition.Column => true,
                (var r, var c) when r == minPosition.Row && c == minPosition.Column => true,
                _ => false
            };

            if (turn)
            {
                currentDirection++;
            }


            if (minPosition.Row > 0)
            {
                var anchor = Anchor();
                nextCandidates = [nextCandidates.Single(c => connections[c].Contains(anchor))];
            }

            if (nextCandidates.Count == 0)
            {
                continue;
            }
            // we must select the correct one here, it should connect to the layer
            // above, use the positions lookup
            currentLight = nextCandidates.First();

            positions.Add(currentLight, currentPosition);
            positionLookup.Add(currentPosition, currentLight);
            visited.Add(currentLight);

            stepCounter++;

        } while(true);
    }

    private static int Problem1(string[] input)
    {
        LoadConnections(input);


        var centerLight = Untangle();


        return centerLight;
    }

   private static Dictionary<int, Position> MoveId1IntoPosition(Dictionary<int, Position> coordinates, Position target)
    {
        Position originalPosition = coordinates[1];
        Position delta = target - originalPosition;

        return coordinates
            .Select(kvp =>
                (
                    kvp.Key,
                    kvp.Value + delta
                )
            ).ToDictionary();
    }

    private static string Problem2(string[] input, bool example = false)
    {
        LoadConnections(input);

        var centerLight = Untangle();

        List<Dictionary<int, Position>> variants = [positions, FlipHorizontal(positions)];

        var altered = positions;

        foreach (var _ in Enumerable.Range(1, 3))
        {
            altered = RotateClockwise(altered);
            var flipped = FlipHorizontal(altered);
            variants.Add(altered);
            variants.Add(flipped);
        }

        Position target = example ? new Position(11, 20) : new Position(47, 30);

        foreach (var variant in variants)
        {
            var moved = MoveId1IntoPosition(variant, target);


            foreach (var __ in Enumerable.Range(1, 4))
            {
                if (TryFit(moved, out string result, example))
                {
                    return result;
                }
            }
        }

        throw new Exception("Solution not found");
    }

    [Fact]
    public void FirstStarTest()
    {
        var input = ReadLineInput();

        Assert.Equal(1352, Problem1(input));
    }

    [Fact]
    public void SecondStarTest()
    {
        var input = ReadLineInput();

        Assert.Equal("34,55", Problem2(input));
    }

    [Fact]
    [Trait("Category", "Example")]
    public void FirstStarExample()
    {
        var exampleInput = ReadExampleLineInput("Example");

        Assert.Equal(6, Problem1(exampleInput));
    }

    [Fact]
    [Trait("Category", "Example")]
    public void SecondStarExample()
    {
        var exampleInput = ReadExampleLineInput("Example");

        Assert.Equal("12,22", Problem2(exampleInput, true));
    }
}
