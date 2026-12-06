using System.Text;
using AoC.Utils;
using Sprache;

namespace AoC.Y2026;

public sealed class Day6 : IPuzzle
{
    private static readonly string Example = @"7-8
6-9,8
1-4,6
5-7,6,2
9-2,4
3-1
8-3
";

    private static readonly LightGrid TestData =
        LightGrid.FromGridLines( Helpers.GridLightsLines.Parse( Example ) );
    private static readonly LightGrid Data =
        LightGrid.FromGridLines( Helpers.GridLightsLines.Parse( AoCInput.GetPuzzleData( 2026, 6 ) ) );

    private static readonly Node2D<long>[] ExamplePos = [
        new Node2D<long>(11, 20),
        new Node2D<long>(10, 22),
        new Node2D<long>(12, 20)
    ];

    private static readonly Node2D<long>[] ActualPos = [
        new Node2D<long>(47, 30),
        new Node2D<long>(29, 59),
        new Node2D<long>(56, 35)
    ];
    public void Part1()
    {
        var data = Data;

        var result = data.LightIDs()
            .Select( num => (num, data.DistanceToEdge( num )) )
            .MaxBy( el => el.Item2 );
        Console.WriteLine( result );
    }

    public void Part2()
    {
        var data = Data;
        var triangle = ActualPos;
        var target = 2026;
        // Get distances to our set lights:
        var distances = triangle.Select( ( pos, i ) => {
            var source = ( long ) i + 1;
            var dist = ShortestPath.BFS(
                source,
                target,
                num => data.Neighbors( num )
            );
            // Return all nodes that distance from the source:
            var nodes = triangle[i].NodesAtDistanceFrom( dist ).ToList();
            return (dist, source, nodes);
        } ).ToList();
        // Get all points that are the set distance from the triangle corners:
        var result = distances.Select( item => item.nodes )
        .Aggregate( ( a, b ) => [.. a.Intersect( b )] ).ToHashSet();
        Console.WriteLine( $"{string.Join( '|', result )}" );

        // Use CORNERS:
        var corners = data.LightIDs()
        .Where( l => data.Neighbors( l ).Count() == 2 )
        .Select( l => {
            var dist = Enumerable.Range( 1, 3 )
            .Select( i => ShortestPath.BFS( l, i, num => data.Neighbors( num ) ) );
            Console.WriteLine( $"{l} is a corner, distances {string.Join( ',', dist )}" );
            return l;
        } ).ToList();
        foreach ( var (c1, c2) in corners.Pairs() )
        {
            Console.WriteLine( $"{c1}<->{c2}: {ShortestPath.BFS( c1, c2, n => data.Neighbors( n ) )}" );
        }
        // Let's check what the distance for the target is to the corners:
        foreach ( var corner in corners )
        {
            Console.WriteLine( $"{target}<->{corner}: {ShortestPath.BFS( corner, target, num => data.Neighbors( num ) )}" );
            Console.WriteLine( $"{1}<->{corner}: {ShortestPath.BFS( corner, 1, num => data.Neighbors( num ) )}" );
        }
    }
}

public record struct GridLightsLine( long ID, List<long> Connections )
{
    public override string ToString()
    {
        return $"{ID}-{string.Join( ',', Connections )}";
    }
}

public record struct LightGrid()
{
    private Dictionary<long, HashSet<long>> Connections { get; set; } = new();

    public IEnumerable<long> LightIDs() => Connections.Keys;

    public static LightGrid FromGridLines( IEnumerable<GridLightsLine> lines )
    {
        var result = new LightGrid();
        foreach ( var line in lines )
        {
            result.Add( line );
        }
        return result;
    }
    public override string ToString()
    {
        var sb = new StringBuilder();
        foreach ( var (k, conns) in Connections )
        {
            sb.AppendLine( $"{k}: {string.Join( ',', conns )}" );
        }
        return sb.ToString();
    }
    public void Add( GridLightsLine line )
    {
        TryAdd( line.ID );
        foreach ( var conn in line.Connections )
        {
            TryAdd( conn );
            Connections[line.ID].Add( conn );
            Connections[conn].Add( line.ID );
        }
    }

    private void TryAdd( long num )
    {
        if ( !Connections.Keys.Contains( num ) ) Connections.Add( num, new() );
    }

    public long DistanceToEdge( long source )
    {
        var conns = Connections;
        return ShortestPath.BFS(
            source,
            num => conns[num].Count() < 4,
            num => conns[num]
        );
    }

    public IEnumerable<long> Neighbors( long num ) => Connections[num];
}

static partial class Helpers
{
    public static readonly Parser<GridLightsLine> GridLightsLine =
        Long.Then( i => Parse.Char( '-' ).Select( _ => i ) )
        .Then( i => Long.DelimitedBy( Parse.Char( ',' ) )
            .Select( conns => new GridLightsLine( i, conns.ToList() ) )
        );

    public static readonly Parser<IEnumerable<GridLightsLine>> GridLightsLines =
        GridLightsLine.DelimitedBy( Parse.LineEnd );

}
