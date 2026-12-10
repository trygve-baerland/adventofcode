using AoC.Utils;

namespace AoC.Y2026;

public sealed class Day10 : IPuzzle
{
    private static readonly string Example = @"###################
#@#...#@....#@....#
#.#.#.#.###.#.#####
#...#.#.#.#.#.#...#
#.#####.#.#.#.#.#.#
#....S#...#S#...#S#
###################

#########################
#@..#.#@....#@..#.#@....#
#.###.#.#####.#.#.#####.#
#.....#.#...#.#.#.#.#...#
#####.#.#.###.###.#.#.###
#....S#....S#....S#....S#
#########################

#########################
#@..#...#@....#.#@......#
#.#.#.#.#.#####.#.#.#####
#.#...#.#.#.....#.#.....#
#.#######.#.###.#.#####.#
#...#...#.#...#.#.#...#.#
#.#.#.###.###.#.#.###.#.#
#.#....S#.....#S#...#..S#
#########################";

    private static IEnumerable<CharMap> TestData = Helpers.ReadLabyrinths(Example);
    private static IEnumerable<CharMap> Data = Helpers.ReadLabyrinths(AoCInput.GetPuzzleData(2026, 10));
    
    public void Part1()
    {
        var data = Data;
        foreach(var map in data)
        {
            Console.WriteLine($"{map}---");
        }
        var result = data.Select(map => {
            return map.Coordinates()
            .Where(p => map[p] == '@')
            .Sum(p => {
                return Graph.BFS(
                    p,
                    q => Tangent2D<int>.Directions()
                        .Select(d => q + d)
                        .Where(r => map.Contains(r) && map[r] != '#')
                ).Where(item => map[item.node] == 'S')
                .Select(item => item.dist)
                .First();
            } );
        } ).Aggregate(1L, (curr, next) => curr*next);
        Console.WriteLine(result);
    }

    public void Part2()
    {

    }
}

partial class Helpers
{
    public static IEnumerable<CharMap> ReadLabyrinths(string s)
    {
        return s.Split("\n\n").Select( CharMap.FromString );
    }
}