using static Util.InputReader;

namespace Puzzles;

// --- Day 04: Phrase ---
public class Day04
{
    private static char[] colors = ['r', 'o', 'y', 'g', 'b', 'v'];

    private static bool TryPattern(string barcode, string pattern)
    {
        if (pattern.Length == 0)
        {
            return false;
        }

        for (int i = 0; i < barcode.Length; i++)
        {
            if (barcode[i] == pattern[i % pattern.Length] || barcode[i] == '?')
            {
                continue;
            }
            else
            {
                return false;
            }
        }

        return true;
    }

    private static int PatternRecurse(string barcode)
    {
        (int pos, int min) PatternMatch(string barcode, string pattern, int pos)
        {
            if (pos == barcode.Length || TryPattern(barcode, pattern))
            {
                return (pos, pattern.Length);
            }

            if (barcode[pos] == '?')
            {
                List<(int pos, int min)> mins = [];
                foreach (var color in colors)
                {
                    mins.Add(PatternMatch(barcode, pattern + color, pos + 1));
                }
                return mins.MinBy(m => m.min);
            }
            else
            {
                return PatternMatch(barcode, pattern + barcode[pos], pos + 1);
            }
        }

        var x = PatternMatch(barcode, "", 0);

        return x.min;
    }

    private static int PatternSearch(string barcode)
    {
        HashSet<string> visited = [];

        Queue<string> queue = [];

        int min = int.MaxValue;

        string pattern = "";

        visited.Add(pattern);
        queue.Enqueue(pattern);

        while (queue.Count > 0)
        {
            pattern = queue.Dequeue();

            if (TryPattern(barcode, pattern))
            {
                return pattern.Length;
            }

            int next = pattern.Length;

            if (barcode[next] == '?')
            {
                foreach (var color in colors)
                {
                    string wildCardPattern = pattern + color;
                    if (visited.Add(wildCardPattern))
                    {
                        queue.Enqueue(wildCardPattern);
                    }
                }
            }
            else
            {
                string colorPattern = pattern + barcode[next];
                if (visited.Add(colorPattern))
                {
                    queue.Enqueue(colorPattern);
                }
            }
        }

        return min;
    }

    private static bool TryPattern2(string barcode, string pattern)
    {
        if (pattern.Length == 0)
        {
            return false;
        }

        for (int b = pattern.Length; b < barcode.Length; b = b + pattern.Length)
        {
            int left = barcode.Length - 1 - b;
            int take = Math.Min(pattern.Length, left);

            string section = barcode.AsSpan(b, take).ToString();

            for (int s = 0; s < section.Length; s++)
            {
                if (section[s] == '?' || pattern[s] == '?' || section[s] == pattern[s])
                {
                    continue;
                }
                else
                {
                    return false;
                }
            }
        }

        return true;
    }

    private static int PatternExpand(string barcode)
    {
        int start = 0;

        bool skip = true;

        while (skip || barcode[start] != '?')
        {
            if (barcode[start] != '?')
            {
                skip = false;
            }
            start++;
        }

        for (int i = start; i < barcode.Length; i++)
        {
            var pattern = barcode.AsSpan(0, i).ToString();

            if (TryPattern2(barcode, pattern))
            {
                return pattern.Length;
            }
        }
        return barcode.Length;
    }

    private static int Problem1(string[] input)
    {
        int sum = 0;

        foreach (var barcode in input)
        {
            int min = PatternSearch(barcode);
            sum += min;
        }

        return sum;
    }

    private static int Problem2(string[] input)
    {
        var barcode = string.Join("", input);

        return PatternExpand(barcode);
    }

    [Fact]
    public void FirstStarTest()
    {
        var input = ReadLineInput();

        Assert.Equal(7862, Problem1(input));
    }

    [Fact]
    public void SecondStarTest()
    {
        var input = ReadLineInput();

        Assert.Equal(1749, Problem2(input));
    }

    [Fact]
    [Trait("Category", "Example")]
    public void FirstStarExample()
    {
        var exampleInput = ReadExampleLineInput("Example");

        Assert.Equal(16, Problem1(exampleInput));
    }

    [Fact]
    [Trait("Category", "Example")]
    public void SecondStarExample()
    {
        var exampleInput = ReadExampleLineInput("Example2");

        Assert.Equal(16, Problem2(exampleInput));
    }
}
