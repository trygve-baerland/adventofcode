using AoC.Utils;
using Sprache;

namespace AoC.Y2026;

public sealed class Day1 : IPuzzle
{
    public IEnumerable<long> TestData = 
        Helpers.IDs.Parse("2026/inputdata/day1_test.txt".GetText()).ToList();
    
    public IEnumerable<long> Data =
        Helpers.IDs.Parse("2026/inputdata/day1.txt".GetText()).ToList();
    public void Part1()
    {
        var data = Data;
        var mostCommon = data.GroupBy(l => l)
            .Select(l => new {
                ID = l.Key,
                Count = l.Count()
            } )
            .OrderByDescending(l => l.Count);
        var result = mostCommon.Take(3).Aggregate(1L, (acc, el) => acc*el.ID);
        
        Console.WriteLine(result); 
    }

    public void Part2()
    {
        var data = Data;
        var mostCommon = data.GroupBy(l => l)
            .Select(l => new {
                ID = l.Key,
                Count = l.Count()
            } )
            .OrderBy(l => l.Count);
        var result = mostCommon.Take(3).Aggregate(1L, (acc, el) => acc*el.ID);
        
        Console.WriteLine(result); 
    }
}

static partial class Helpers
{
    private static readonly Parser<long> Long = Parse.Number.Select( long.Parse );

    public static readonly Parser<IEnumerable<long>> IDs =
        Long.DelimitedBy(Parse.LineEnd);
}