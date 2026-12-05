using System.Text.RegularExpressions;
using static Util.InputReader;

namespace Puzzles;


// --- Day 05: Rhythmic Factory ---
public class Day05
{
    public abstract record Button
    {
        public abstract int Execute(int display);
        public abstract string Describe();
    }

    public record Number(int A) : Button
    {
        public override int Execute(int display) => display == 0 ? A : display * 10 + A;
        public override string Describe() => $"[{A}]";
    }

    public record Multiply(int A) : Button
    {
        public override int Execute(int display) => display * A;
        public override string Describe() => $"[*{A}]";
    }

    public record Divide(int A) : Button
    {
        public override int Execute(int display) => display / A;
        public override string Describe() => $"[/{A}]";
    }

    public record Replace(string A, string B) : Button
    {
        public override int Execute(int display) => int.Parse(display.ToString().Replace(A, B));
        public override string Describe() => $"[{A}->{B}]";
    }

    public record Octal() : Button
    {
        public override int Execute(int display) => int.Parse(Convert.ToString(display, 8));
        public override string Describe() => $"[oct]";
    }

    public record Backspace() : Button
    {
        public override int Execute(int display) => display / 10;
        public override string Describe() => $"[bksp]";
    }

    public static List<Button> ParseButtons(string input)
    {
        List<Button> buttons = [];

        var parts = input.Split(" ");

        Regex number = new Regex(@"\[\d\]");
        Regex multiply = new Regex(@"\[\*\d\]");
        Regex divide = new Regex(@"\[\/\d\]");
        Regex replace = new Regex(@"\[\d\->\d\]");
        Regex octal = new Regex(@"\[oct\]");
        Regex backspace = new Regex(@"\[bksp\]");

        foreach (var button in parts)
        {
            if (number.IsMatch(button))
            {
                buttons.Add(new Number(int.Parse(button.AsSpan(1, 1))));
            }
            else if (multiply.IsMatch(button))
            {
                buttons.Add(new Multiply(int.Parse(button.AsSpan(2, 1))));
            }
            else if (divide.IsMatch(button))
            {
                buttons.Add(new Divide(int.Parse(button.AsSpan(2, 1))));
            }
            else if (replace.IsMatch(button))
            {
                var a = button.AsSpan(1, 1).ToString();
                var b = button.AsSpan(4, 1).ToString();

                buttons.Add(new Replace(a, b));
            }
            else if (octal.IsMatch(button))
            {
                buttons.Add(new Octal());
            }
            else if (backspace.IsMatch(button))
            {
                buttons.Add(new Backspace());
            }
        }

        return buttons;
    }

    public static int Execute(string input)
    {
        var buttons = ParseButtons(input);

        HashSet<int> results = [];

        foreach (var button1 in buttons)
        {
            int display = 0;

            display = button1.Execute(display);

            results.Add(display);

            foreach (var button2 in buttons)
            {
                display = 0;

                display = button1.Execute(display);
                display = button2.Execute(display);

                results.Add(display);

                foreach (var button3 in buttons)
                {
                    display = 0;

                    display = button1.Execute(display);
                    display = button2.Execute(display);
                    display = button3.Execute(display);

                    results.Add(display);
                }
            }
        }

        return results.Sum();
    }

    public static int Execute2(string input)
    {
        var buttons = ParseButtons(input);

        HashSet<int> displays = [];

        void Press(int display, Button button)
        {
            int newDisplay = button.Execute(display);

            if (newDisplay > 9999)
            {
                return;
            }

            if (!displays.Add(newDisplay))
            {
                return;
            }

            foreach (var b in buttons)
            {
                Press(newDisplay, b);
            }
        }

        foreach (var button in buttons)
        {
            Press(0, button);
        }

        return displays.Sum();
    }

    private static int Problem1(string input)
    {
        return Execute(input);
    }

    private static int Problem2(string input)
    {
        return Execute2(input);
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
