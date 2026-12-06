using AoC.Utils;

namespace AoC.Y2026;

public sealed class Day3 : IPuzzle
{
    private static readonly string Example = @"#.###
.##.#
##.##
.#.#.
.##.#";

    private CharMap TestData = CharMap.FromString( Example );
    private CharMap Data = CharMap.FromString( AoCInput.GetPuzzleData( 2026, 3 ) );
    public void Part1()
    {
        var data = Data;
        var dv = new Tangent2D<int>( 1, 1 );
        var numSquares = 0L;
        foreach ( var x in data.Coordinates().Where( c => c.X < data.Height - 1 && c.Y < data.Width - 1 ) )
        {
            if ( data[x] != '#' ) continue;

            var remainingHeight = data.Height - x.X - 1;
            foreach ( var dx in Enumerable.Range( 1, remainingHeight ).Select( n => new Tangent2D<int>( n, 0 ) ) )
            {
                if ( ForestMap.IsSquare( data, x, dx ) )
                {
                    numSquares += 1;
                }
            }
        }
        Console.WriteLine( numSquares );
    }

    public void Part2()
    {

        var data = Data;
        var dv = new Tangent2D<int>( 1, 1 );
        var numSquares = 0L;
        foreach ( var x in data.Coordinates().Where( c => c.X < data.Height - 1 && c.Y < data.Width - 1 ) )
        {
            if ( data[x] != '#' ) continue;

            for ( int n = 1; n < data.Height; n++ )
            {
                for ( int m = 0; m < n; m++ )
                {
                    var dx = new Tangent2D<int>( n - m, m );
                    if ( ForestMap.IsSquare( data, x, dx ) )
                    {
                        numSquares += 1;
                    }
                }
            }
        }
        Console.WriteLine( numSquares );
    }
}

static partial class ForestMap
{
    // Checks that all corners are trees
    public static bool IsSquare( CharMap map, Node2D<int> x1, Tangent2D<int> d1 )
    {
        var x11 = x1 + d1;
        if ( !map.Contains( x11 ) || map[x11] != '#' ) return false;
        var d2 = d1.TurnLeft();
        var x12 = x1 + d2;
        if ( !map.Contains( x12 ) || map[x12] != '#' ) return false;
        var x2 = x11 + d2;
        return map.Contains( x2 ) && map[x2] == '#';
    }
}
