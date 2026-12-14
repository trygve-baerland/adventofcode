using System.Text;
using AoC.Utils;
using Sprache;

namespace AoC.Y2026;

public sealed class Day12 : IPuzzle
{
    private static readonly string Example = """
Room "T":

92tt9
2929t
TTt2T
ttt29
99t9t

##.##
##..#
..#..
#...#
##.##


Room "t":

t9tt9
9t2tt
t9t9t
tt22t
9tt29

##.##
##..#
..#..
#..##
##.##


Room "9":

92229
ttt9t
t2ttt
t9t29
9tt9t

##.##
###.#
..#..
#.###
##.##


Room "2":

92299
222t2
222t2
9t222
29229

##.##
#..##
..#..
##..#
##.##
""";

    private static readonly IEnumerable<WorkshopSchematic> TestData =
        Helpers.Schematics.Parse( Example );
    private static readonly IEnumerable<WorkshopSchematic> Data =
        Helpers.Schematics.Parse( AoCInput.GetPuzzleData( 2026, 12 ) );

    public void Part1()
    {
        var data = Data;
        var solver = Solver.FromSchematics( data );
        Console.WriteLine( solver.ShortestDistance( 'T', 8, Tangent2D<int>.Left, Tangent2D<int>.Right ) );
    }

    public void Part2()
    {

    }
}

public class Solver
{
    private Dictionary<char, WorkshopSchematic> Schematics { get; set; } = new();
    private Dictionary<(char room, int level, Tangent2D<int> from, Tangent2D<int> to), long?> Cache = new();

    internal static Solver FromSchematics( IEnumerable<WorkshopSchematic> schematics ) =>
        new Solver {
            Schematics = schematics.ToDictionary( schema => schema.Id )
        };

    private IEnumerable<Node2D<int>> EdgeNodes( char room, Tangent2D<int> dir )
    {
        var schema = Schematics[room];
        if ( dir == Tangent2D<int>.Left )
            return Enumerable.Range( 0, schema.Recursive.Height )
                .Select( i => new Node2D<int>( i, 0 ) );
        if ( dir == Tangent2D<int>.Right )
            return Enumerable.Range( 0, schema.Recursive.Height )
                .Select( i => new Node2D<int>( i, schema.Recursive.Width - 1 ) );
        if ( dir == Tangent2D<int>.Up )
            return Enumerable.Range( 0, schema.Recursive.Width )
                .Select( j => new Node2D<int>( 0, j ) );
        if ( dir == Tangent2D<int>.Down )
            return Enumerable.Range( 0, schema.Recursive.Width )
                .Select( j => new Node2D<int>( schema.Recursive.Height - 1, j ) );

        throw new Exception( $"Unexpected direction '{dir}'" );
    }

    internal long? ShortestDistanceMundane( char room, Tangent2D<int> from, Tangent2D<int> to )
    {
        var map = Schematics[room].Mundane;
        var source = EdgeNodes( room, from ).First( p => map[p] == '.' );
        var target = EdgeNodes( room, to ).First( p => map[p] == '.' );
        var bfs = Graph.BFS( source, p => Tangent2D<int>.Directions()
            .Select( dir => p + dir )
            .Where( q => map.Contains( q ) && map[q] != '#' )
        );
        foreach ( var item in bfs )
        {
            if ( item.node == target ) return item.dist;
        }
        return null;
    }

    internal long? ShortestDistance( char room, int level, Tangent2D<int> from, Tangent2D<int> to )
    {
        // Short-circuit if already found:
        if ( Cache.ContainsKey( (room, level, from, to) ) ) return Cache[(room, level, from, to)];
        // We short-circuit if we reached the bottom:
        if ( level < 0 )
        {
            var result = ShortestDistanceMundane( room, from, to );
            Cache[(room, level, from, to)] = result;
            return result;
        }

        var schema = Schematics[room];
        var sources = EdgeNodes( room, from )
            .Select( e => (e, from) );
        var targets = EdgeNodes( room, to )
            .Select( e => (e, to) )
            .ToList();

        var queue = new PriorityQueue<(Node2D<int>, Tangent2D<int>), long>();
        foreach ( var source in sources )
        {
            queue.Enqueue( source, 0L );
        }

        var self = this;
        var dijkstra = Graph.Dijkstra(
            p => self.NeighborsOf( room, p.Item1, p.Item2, level ),
            queue
        );
        foreach ( var item in dijkstra )
        {
            if ( targets.Contains( item.node ) )
            {
                var result = item.weight;
                Cache[(room, level, from, to)] = result;
                return result;
            }
        }
        Cache[(room, level, from, to)] = null;
        return null;
    }

    private IEnumerable<((Node2D<int> coor, Tangent2D<int> dir), long dist)> NeighborsOf(
        char room,
        Node2D<int> pos,
        Tangent2D<int> dir,
        int level )
    {
        // First, we'll get the one on the same level, directly adjacent to where we are:
        var cand = pos + dir;
        if ( Schematics[room].Recursive.Contains( cand ) )
        {
            yield return ((cand, -dir), 1L);
        }

        // Next, we should get all the other directions in the same node.
        // The distance between these nodes should be calculated using Dijkstra, or something...
        var nroom = Schematics[room].Recursive[pos];
        foreach ( var ndir in Tangent2D<int>.Directions() )
        {
            if ( ndir == dir ) continue;
            // To get the actual edge weight, we need to calculate the shortest distance:
            var dist = ShortestDistance( nroom, level - 1, dir, ndir );
            if ( dist == null ) continue;
            yield return ((pos, ndir), dist.Value);
        }
    }
}

internal record struct WorkshopSchematic( char Id, CharMap Recursive, CharMap Mundane )
{
    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.AppendLine( $"""Room "{Id}":""" );
        sb.AppendLine( "" );
        sb.AppendLine( $"{Recursive}" );
        sb.AppendLine( $"{Mundane}" );
        return sb.ToString();
    }
}

internal partial class Helpers
{
    public static readonly Parser<char> MapElement =
        Parse.LetterOrDigit.Or( Parse.Chars( ['.', '#'] ) );

    public static readonly Parser<CharMap> Map =
        MapElement.AtLeastOnce().DelimitedBy( Parse.LineEnd ).Select( lines => string.Join( '\n', lines.Select( l => string.Concat( l ) ) ) )
        .Select( CharMap.FromString );

    public static readonly Parser<WorkshopSchematic> Schematic =
        Parse.String( "Room \"" ).Then( _ => Parse.LetterOrDigit.Select( i => i ) )
        .Then( i => Parse.String( "\":" ).Select( _ => i ) )
        .Then( i => Parse.LineEnd.Then( _ => Parse.LineEnd ).Select( _ => i ) )
        .Then( i => Map.Select( r => (i, r) ) )
        .Then( item => Parse.LineEnd.Then( _ => Parse.LineEnd ).Select( _ => item ) )
        .Then( item => Map.Select( m => new WorkshopSchematic( item.i, item.r, m ) ) );

    public static readonly Parser<IEnumerable<WorkshopSchematic>> Schematics =
        Schematic.DelimitedBy( Parse.LineEnd.Then( _ => Parse.LineEnd ).Then( _ => Parse.LineEnd ) );
}
