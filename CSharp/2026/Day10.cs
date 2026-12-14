using System.Dynamic;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Transactions;
using AoC.Utils;
using MathNet.Numerics.Financial;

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

    private static IEnumerable<CharMap> TestData = Helpers.ReadLabyrinths( Example );
    private static IEnumerable<CharMap> Data = Helpers.ReadLabyrinths( AoCInput.GetPuzzleData( 2026, 10 ) );

    public void Part1()
    {
        var data = Data;
        var result = data.Select( map => map.Coordinates()
            .Where( p => map[p] == '@' )
            .Sum( p => Graph.BFS(
                    p,
                    q => Tangent2D<int>.Directions()
                        .Select( d => q + d )
                        .Where( r => map.Contains( r ) && map[r] != '#' )
                ).Where( item => map[item.node] == 'S' )
                .Select( item => item.dist )
                .First()
            )
        ).Aggregate( 1L, ( curr, next ) => curr * next );
        Console.WriteLine( result );
    }

    public void Part2()
    {
        var data = Data;
        var result = data.Select( map => {
            // We start with every point at '@':
            var source = new RobotPositions( map.Coordinates().Where( x => map[x] == '@' ).ToArray() );
            var cache = new RobotHeuristicCache( map );
            var dist = Graph.AStar(
                source,
                node => Tangent2D<int>.Directions().Select( d => Helpers.MoveRobotsInConcert( map, node, d ) ),
                node => node.xs.Max( x => cache.Get( x ) )
            ).Where( item => item.node.xs.All( x => map[x] == 'S' ) )
            .Select( item => item.dist ).First();
            return dist;
        } ).Aggregate( 1L, ( curr, next ) => curr * next );
        Console.WriteLine( result );
    }
}

public sealed record class RobotPositions( Node2D<int>[] xs ) : IEquatable<RobotPositions>
{
    public bool Equals( RobotPositions? other ) =>
        other is not null && xs.AsSpan().SequenceEqual( other.xs );

    public override int GetHashCode()
    {
        var h = new HashCode();
        foreach ( var x in xs ) h.Add( x );
        return h.ToHashCode();
    }
}

class RobotHeuristicCache( CharMap map )
{
    private Dictionary<Node2D<int>, long> Cache = new();

    public long Get( Node2D<int> x )
    {
        if ( Cache.ContainsKey( x ) ) return Cache[x];

        var dist = Graph.BFS(
            x,
            q => Tangent2D<int>.Directions()
                        .Select( d => q + d )
                        .Where( r => map.Contains( r ) && map[r] != '#' )
            ).Where( item => map[item.node] == 'S' )
            .Select( item => item.dist )
            .First();
        Cache[x] = dist;
        return dist;
    }
}
partial class Helpers
{
    public static RobotPositions MoveRobotsInConcert( CharMap map, RobotPositions pos, Tangent2D<int> d )
    {
        var newPos = pos.xs.Select( x => {
            var cand = x + d;
            if ( map.Contains( cand ) && map[cand] != '#' ) return cand;
            return x;
        } ).ToArray();
        return new RobotPositions( newPos );
    }

    public static IEnumerable<CharMap> ReadLabyrinths( string s )
    {
        return s.Split( "\n\n" ).Select( CharMap.FromString );
    }
}
