using static Util.InputReader;

namespace Puzzles;


// --- Day 05: Rhythmic Factory ---
public class Day05
{
    public static List<Func<int, int>> ParseButtons(string input)
    {
        var parts = input.Split(" ");

        List<Func<int, int>> buttons = [];

        foreach (var button in parts)
        {
            Func<int, int> function = button switch
            {
                ['[', var c, ']'] => (int display) => display * 10 + (c - '0'),
                ['[', '*', var c, ']'] => (int display) => display * (c - '0') ,
                ['[', '/', var c, ']'] => (int display) => display / (c - '0'),
                ['[', var a, '-', '>', var b,  ']'] => (int display) => int.Parse(display.ToString().Replace(a, b)),
                "[oct]" => (int display) => int.Parse(Convert.ToString(display, 8)),
                "[bksp]" => (int display) => display / 10,
                _ => throw new ArgumentException("")
            };

            buttons.Add(function);
        }

        return buttons;
    }

    public static int Execute(string input, int? maxDepth = null)
    {
        var buttons = ParseButtons(input);

        HashSet<int> displays = [];

        void Press(int display, Func<int, int> button, int depth)
        {
            if (depth > maxDepth)
            {
                return;
            }

            int newDisplay = button(display);

            if (newDisplay > 9999)
            {
                return;
            }

            if (!displays.Add(newDisplay) && maxDepth == null)
            {
                return;
            }

            foreach (var b in buttons)
            {
                Press(newDisplay, b, depth + 1);
            }
        }

        foreach (var button in buttons)
        {
            Press(0, button, 1);
        }

        return displays.Sum();
    }

    private static int Problem1(string input)
    {
        return Execute(input, 3);
    }

    private static int Problem2(string input)
    {
        return Execute(input);
    }

    [Fact]
    public void FirstStarTest()
    {
        var input = ReadInput();

        Assert.Equal(18957, Problem1(input));
    }

    [Fact]
    public void SecondStarTest()
    {
        var input = ReadInput();

        Assert.Equal(40767683, Problem2(input));
    }

    [Fact]
    [Trait("Category", "Example")]
    public void FirstStarExample()
    {
        var exampleInput = ReadExampleInput("Example");

        Assert.Equal(4268, Problem1(exampleInput));
    }

    [Fact]
    [Trait("Category", "Example")]
    public void SecondStarExample()
    {
        var exampleInput = ReadExampleInput("Example");

        int actual = Problem2(exampleInput);
        Assert.Equal(35332647, actual);
    }
}
