using System.Text;
using AoC.Utils;
using Sprache;

namespace AoC.Y2026;

public sealed class Day9 : IPuzzle
{
    private static readonly string Example = @"...#..
......
F...F.
L..7..
......
...#..";

    private static readonly MapWithTraces TestData = MapWithTraces.FromString( Example );
    private static readonly MapWithTraces Data = MapWithTraces.FromString( AoCInput.GetPuzzleData( 2026, 9 ) );

    public void Part1()
    {
        var data = Data;
        var counter = 0;
        while ( data.Sweep() )
        {
            counter++;
        }
        var result = data.Map.Coordinates()
            .Sum( data.PrintTimeAt );
        Console.WriteLine( result );
    }

    public void Part2()
    {
        var data = Data;
        var counter = 0;
        while ( data.Sweep() )
        {
            counter++;
        }
        data.Repair();
        var result = data.Map.Coordinates()
            .Sum( data.PrintTimeAt );
        Console.WriteLine( result );
    }
}

internal record class MapWithTraces( CharMap Map )
{
    public Dictionary<Node2D<int>, char> Traces = new();
    private Dictionary<char, List<Tangent2D<int>>> DirsForTraceType = new Dictionary<char, List<Tangent2D<int>>> {
        ['|'] = [Tangent2D<int>.Up, Tangent2D<int>.Down],
        ['-'] = [Tangent2D<int>.Left, Tangent2D<int>.Right],
        ['F'] = [Tangent2D<int>.Right, Tangent2D<int>.Down],
        ['7'] = [Tangent2D<int>.Left, Tangent2D<int>.Down],
        ['J'] = [Tangent2D<int>.Left, Tangent2D<int>.Up],
        ['L'] = [Tangent2D<int>.Right, Tangent2D<int>.Up]
    };

    public char At( Node2D<int> p )
    {
        if ( Traces.ContainsKey( p ) ) return Traces[p];
        return Map[p];
    }

    public void SetAt( Node2D<int> p, char v )
    {
        Traces[p] = v;
    }

    public long PrintTimeAt( Node2D<int> p )
    {
        var baseNum = At( p ) switch {
            '|' => 2L,
            '-' => 3L,
            'F' => 5L,
            '7' => 7L,
            'L' => 11L,
            'J' => 13L,
            _ => 0L
        };
        var factor = ( long ) (1 + p.X + 1000 * p.Y);
        return baseNum * factor;
    }
    public static MapWithTraces FromString( string s ) => new( CharMap.FromString( s ) );

    public bool Sweep()
    {
        var changed = false;
        foreach ( var p in Map.Coordinates() )
        {
            var c = At( p );
            if ( c != '.' ) continue;
            var poss = PossibilitiesAt( p ).ToList();
            if ( poss.Count() == 1 )
            {
                changed = true;
                SetAt( p, poss.First() );
            }
        }
        return changed;
    }

    public void Repair()
    {
        // Get all coordinates in need of repair:
        var needsRepair = Map.Coordinates()
        .Where( p => At( p ) == '.' )
        .ToList();

        // We should try to group them:
        var groups = new List<HashSet<Node2D<int>>>();
        var self = this;
        foreach ( var p in needsRepair )
        {
            if ( !groups.Any( s => s.Contains( p ) ) )
            {
                groups.Add( Graph.BFS(
                    p,
                    node => Tangent2D<int>.Directions()
                        .Select( d => node + d )
                        .Where( q => self.Map.Contains( q ) && self.At( q ) == '.' )
                ).Select( item => item.node )
                .ToHashSet()
                );
            }
        }
        // Next, we should go through each group and try to find the valid configuration.
        foreach ( var group in groups )
        {
            Console.WriteLine( $"Group has {group.Count()} elements" );
            foreach ( var p in group )
            {
                Console.WriteLine( $"{p}: {string.Join( ',', PossibilitiesAt( p ) )}" );
            }
            Console.WriteLine( $"=================================" );
        }
    }



    public IEnumerable<char> PossibilitiesAt( Node2D<int> p )
    {
        var dirsMap = DirsForTraceType;
        var self = this;
        return dirsMap.Where( item => {
            var c = item.Key;
            var dirs = Tangent2D<int>.Directions();
            return dirs.All( dir => {
                var q = p + dir;
                if ( dirsMap[c].Contains( dir ) )
                {
                    if ( !self.Map.Contains( q ) ) return false;
                    var qc = self.At( q );
                    if ( qc == '#' ) return false;
                    if ( qc == '.' ) return true;
                    return dirsMap[qc].Contains( -dir );
                }
                // Now we need to make sure that we're not blocking anything:
                if ( !self.Map.Contains( q ) ) return true;
                var qcc = self.At( q );
                if ( qcc == '.' ) return true;
                if ( qcc == '#' ) return true;
                return !dirsMap[qcc].Contains( -dir );
            } );
        } ).Select( item => item.Key );
    }

    public override string ToString()
    {
        var builder = new StringBuilder();
        for ( int i = 0; i < Map.Height; i++ )
        {
            for ( int j = 0; j < Map.Width; j++ )
            {
                var p = new Node2D<int>( i, j );
                builder.Append( At( p ) );
            }
            builder.Append( '\n' );
        }
        return builder.ToString();
    }
}

static partial class Helpers
{
}
