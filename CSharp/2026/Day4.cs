using AoC.Utils;
using Sprache;

namespace AoC.Y2026;

public sealed class Day4 : IPuzzle
{
    private static readonly string Example = @"rro??
?g
?g???
??r?????
??g?
??
yy?v?o
???v
b?g??
?y??v?or
????r?o
??
?????
?r??v?r 
";

    private static readonly IEnumerable<List<char>> TestData = Helpers.BarCodes.Parse( Example );
    private static readonly IEnumerable<List<char>> Data = Helpers.BarCodes.Parse( AoCInput.GetPuzzleData( 2026, 4 ) );
    public void Part1()
    {
        var data = Data;
        var result = data.Sum( Helpers.ShortestInstruction );
        Console.WriteLine( result );
    }

    public void Part2()
    {
        var data = Data.SelectMany( x => x ).ToList();
        Console.WriteLine( Helpers.ShortestInstruction( data ) );
    }
}

static partial class Helpers
{
    public static readonly Parser<IEnumerable<List<char>>> BarCodes =
        Parse.Letter.Or( Parse.Char( '?' ) ).Many().Select( c => c.ToList() ).DelimitedBy( Parse.LineEnd );

    public static long ShortestInstruction( List<char> barcode )
    {
        for ( int n = 1; n < barcode.Count(); n++ )
        {
            if ( CheckInstructionLength( barcode, n ) ) return n;
        }
        return barcode.Count();
    }

    public static bool CheckInstructionLength( List<char> barcode, int n )
    {
        for ( int j = 0; j < n; j++ )
        {
            char mustBe = '?';
            for ( int k = 0; k <= barcode.Count() / n; k++ )
            {
                if ( k * n + j >= barcode.Count() ) break;
                char curLetter = barcode[k * n + j];
                if ( curLetter != '?' )
                {
                    if ( mustBe == '?' )
                    {
                        mustBe = curLetter;
                    }
                    else if ( curLetter != mustBe )
                    {
                        return false;
                    }
                }
            }
        }
        return true;
    }
}
