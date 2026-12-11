using AoC.Utils;
using Sprache;

namespace AoC.Y2026;

public sealed class Day8 : IPuzzle
{
    private static readonly string Example = @"Seed: abcde
Password start: 60
Password length: 8";
    private static readonly PasswordSeed TestData = Helpers.PasswordSeed.Parse( Example );
    private static readonly PasswordSeed Data = Helpers.PasswordSeed.Parse( AoCInput.GetPuzzleData( 2026, 8 ) );
    public void Part1()
    {
        var data = Data;
        var gen = data.Generate( 0 );
        Console.WriteLine( string.Concat( gen ) );
    }

    public void Part2()
    {
        var data = Data;
        var offset = 100000000000000;
        var gen = data.Generate( offset );
        Console.WriteLine( string.Concat( gen ) );
    }
}

public record struct PasswordSeed( List<char> seed, int start, int length )
{
    public override string ToString()
    {
        return $"{string.Concat( seed )} ({start}, {length})";
    }

    private List<long> HardCoded = [0, 2, 1, 4, 3, 2, 6, 5, 4, 3];

    public int Length() => start + length;

    public List<char> Generate( long offset )
    {
        List<char> result = new();
        for ( long j = offset + start - 1; j < offset + Length() - 1; j++ )
        {
            result.Add( PasswordAt( j ) );
        }
        return result;
    }
    public char PasswordAt( long index )
    {
        var offset = seed.Count();
        if ( index < offset ) return seed[( int ) index];
        // Hard coded steps:
        if ( index - offset < HardCoded.Count() ) return PasswordAt( HardCoded[( int ) index - offset] );
        var oindex = index - offset;
        var N = ( long ) ((-1 + System.Math.Sqrt( 1 + 8 * oindex )) / 2.0);
        var rem = oindex - N * (N + 1) / 2;
        var j = 2 * N - rem;
        return PasswordAt( j );
    }
}

static partial class Helpers
{
    public static readonly Parser<int> Int =
        Parse.Number.Select( int.Parse );

    public static readonly Parser<PasswordSeed> PasswordSeed =
        Parse.String( "Seed: " )
        .Then( _ => Parse.Letter.Many().Select( cs => cs.ToList() ) )
        .Then( seed => Parse.LineEnd.Select( _ => seed ) )
        .Then( seed => Parse.String( "Password start: " ).Select( _ => seed ) )
        .Then( seed => Int.Select( i => (seed, i) ) )
        .Then( seed => Parse.LineEnd.Select( _ => seed ) )
        .Then( seed => Parse.String( "Password length: " ).Select( _ => seed ) )
        .Then( seed => Int.Select( l => (seed.seed, seed.i, l) ) )
        .Select( item => new PasswordSeed( item.seed, item.i, item.l ) );

}
