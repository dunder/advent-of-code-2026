using System.Runtime;
using Microsoft.Testing.Platform.Extensions.ArtifactPostProcessing;
using Util;
using static Util.InputReader;

namespace Puzzles;

// --- Day 06: Obscured Airfield ---
public class Day06
{
    private static Dictionary<int, List<int>> ParseConnections(string[] input)
    {
        Dictionary<int, List<int>> connections = [];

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

        return connections;
    }

    private static void Disconnect(Dictionary<int, List<int>> connections, int light)
    {
        var connected = connections[light];

        foreach (var c in connected)
        {
            connections[c].Remove(light);
        }

        connections.Remove(light);
    }

    private static int FindNextStart(Dictionary<int, List<int>> connetions, int start)
    {
        int side = connetions[start].First();
        return connetions[side].Single(light => connetions[light].Count == 4);
    }

    private static (List<int> outerLights, int nextStartCorner) UntangleOuterLayer(Dictionary<int, List<int>> connections, int fromCornerLight)
    {
        var corners = connections.Where(kvp => kvp.Value.Count == 2);

        int start = fromCornerLight;
        int nextStartCandidate = FindNextStart(connections, start);
        int next = connections[start].First();

        List<int> outerLights = [start, next];

        while (true)
        {
            Func<int, bool> hasNextSide = light => connections[light].Count < 4 && !outerLights.Contains(light);
            if (connections[next].Any(hasNextSide))
            {
                next = connections[next].First(hasNextSide);
                outerLights.Add(next);
            }
            else
            {
                break;
            }
        }

        return (outerLights, nextStartCandidate);
    }

    private static int Problem1(string[] input)
    {
        var connections = ParseConnections(input);

        int startCorner = connections.First(kvp => kvp.Value.Count == 2).Key;

        do
        {
            (List<int> outerLights, startCorner) = UntangleOuterLayer(connections, startCorner);

            foreach (var light in outerLights)
            {
                Disconnect(connections, light);
            }

         } while(connections.Count > 1);


        return connections.Single().Key;
    }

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


        // en rad blir en ny kolumn
        // en kolumn blir en ny rad

        // första raden blir sista kolumnen
        // sista raden blir första kolumnen

        // första kolumnen blir första raden
        // sista kolumnen blir sista raden


        return coordinates
            .Select(kvp =>
                (
                    kvp.Key,
                    new Position(kvp.Value.Column, maxRow - kvp.Value.Row)
                )
            ).ToDictionary();
    }

   private static Dictionary<int, Position> MoveId1IntoPosition(Dictionary<int, Position> coordinates, Position target)
    {
        var maxRow = coordinates.Values.Max(v => v.Row);
        var maxColumn = coordinates.Values.Max(v => v.Column);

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

    private static Dictionary<int, Position> RotateAround(Dictionary<int, Position> coordinates, Position rotatePosition)
    {
        var minRow = coordinates.Values.Min(v => v.Row);
        var minColumn = coordinates.Values.Min(v => v.Column);

        var maxRow = coordinates.Values.Max(v => v.Row);
        var maxColumn = coordinates.Values.Max(v => v.Column);

        // ny min rad blir målets rad - (kolumnmax - målets kolumn)
        // ny max rad blir målets rad + (målets kolumn - kolumnmin)

        // ny min kolumn blir målets kolumn - (målets rad - radmin)
        // ny max kolumn blir målets kolumn - (radmax - målets rad)

        // origo == (8, 10) rad 8 kolumn 10

        // min rad: 5
        // max rad: 9

        // min kolumn: 9
        // max kolumn: 13

        // (8, 9)  -> (9, 10)
        // (8, 10) -> (8, 10)
        // (8, 11) -> (7, 10)

        // (7, 10) -> (8, 9)
        // (7, 11) -> (7, 9)
        // (7, 12) -> (6, 9)

        // (9, 9)  -> (9, 11)
        // (9, 10) -> (8, 11)
        // (9, 11) -> (7, 11)

        // referens: (8, 10)

        // (8, 9) ->

        // raden blir referenskolumnen + kolumnavståndet till referenskolumnen




        // kolumnen blir referensraden + radavståndet till referensraden


        // (9, 11) -> (7, 11)

        // räkna ut delta mellan kolumnerna och raderna (med tecken)

        // rad +1, kolumn +1

        // 10 - 9 = +1
        // 8 - 9 = -1

        // (7, 11) -> (7, 9)

        // rad -1, kolumn +1

        return coordinates
            .Select(kvp =>
                (
                    kvp.Key,
                    new Position(
                        rotatePosition.Column + (rotatePosition.Column - kvp.Value.Column),
                        kvp.Value.Row + (kvp.Value.Row - rotatePosition.Row))
                )
            ).ToDictionary();
    }

    private static bool TryFit(Dictionary<int, Position> coordinates, out string result, int rotations, bool example = false)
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
            result = $"{check.Row},{check.Column}";
            return true;
        }

        return false;
    }

    private static string Problem2(string[] input, bool example = false)
    {
        Dictionary<int, List<int>> connections = ParseConnections(input);
        var original = new Dictionary<int, List<int>>(connections);

        int startCorner = connections.First(kvp => kvp.Value.Count == 2).Key;

        Dictionary<int, Position> coordinates = [];

        Position currentCorner = new(0, 0);

        void MarkCoordinates(List<int> outerLights, Position currentCorner)
        {
            int direction = -1;

            int row = currentCorner.Row;
            int column = currentCorner.Column;

            foreach (var light in outerLights)
            {
                if (connections[light].Count == 2)
                {
                    direction++;
                }

                coordinates.Add(light, new (row, column));

                if (direction == 0)
                {
                    column++;
                }
                else if (direction == 1)
                {
                    row++;
                }
                else if (direction == 2)
                {
                    column--;
                }
                else
                {
                    row--;
                }
            }
        }

        do
        {
            (List<int> outer, startCorner) = UntangleOuterLayer(connections, startCorner);

            MarkCoordinates(outer, currentCorner);

            foreach (var light in outer)
            {
                Disconnect(connections, light);
            }

            currentCorner = currentCorner + new Position(1, 1);

         } while(connections.Count > 1);


        Position target = example ? new Position(11, 20) : new Position(47, 30);

        var moved = MoveId1IntoPosition(coordinates, target);

        var rotated = RotateAround(moved, target);

        int rotations = 0;

        foreach (var _ in Enumerable.Range(1, 4))
        {
            if (TryFit(rotated, out string result, rotations, example))
            {
                return result;
            }

            rotated = RotateAround(rotated, target);

            // if (TryFit(flipped, out result, rotations, example))
            // {
            //     return result;
            // }

            // rotated = RotateClockwise(rotated);
            rotations++;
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

        // 49,40 That's not the right answer.
        // 40,49 That's not the right answer.
        // 55,34 That's not the right answer
        Assert.Equal("", Problem2(input));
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
