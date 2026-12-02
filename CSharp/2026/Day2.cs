using AoC.Utils;
using Sprache;

namespace AoC.Y2026;

public sealed class Day2 : IPuzzle
{
    private static readonly char[] Waypoints = [.. "roygbv"];
    private static readonly long[][] Distances = [[6, 1, 2, 3, 4, 5],
        [5, 6, 1, 2, 3, 4],
        [4, 5, 6, 1, 2, 3], 
        [3, 4, 5, 6, 1, 2],
        [2, 3, 4, 5, 6, 1],
        [1, 2, 3, 4, 5, 6]];
    private static readonly string Example = @"vvvvvv";

    public IEnumerable<char> TestProgram = Helpers.Program.Parse(Example);

    public IEnumerable<char> Program = Helpers.Program.Parse(AoCInput.GetPuzzleData(2026, 2));
    public void Part1()
    {
        var data = Program;
        var start = 'r';
        var pos = 0;
        var distance = 0L;

        foreach(var el in data)
        {
            // Get position on railroad:
            var newPos = Waypoints.IndexOf(el);
            //var travel = Helpers.ModMinus(distance, newPos);
            var travel = Distances[pos][newPos];
            distance += travel;
            start = el;
            pos = newPos;
        }
        Console.WriteLine(distance);
    }

    public void Part2()
    {
        var data = Program;
        var counts = data.GroupBy(l => l)
            .Select(g => new {
                ID = g.Key,
                Count = g.Count()
            } )
            .ToDictionary(g => g.ID);
        Console.WriteLine(6*counts.Sum(e => e.Value.Count-1) + 25);
    }
}

static partial class Helpers
{
    public static readonly Parser<IEnumerable<char>> Program = 
        Parse.Letter.Many();

    public static long ModMinus(long a, long b)
    {
        var res = Utils.Math.MathMod(b-a, 6L);
        if (res == 0) res += 6L;
        return res;
    }
}