using AoC.Utils;
using Sprache;

namespace AoC.Y2026;

public sealed class Day5 : IPuzzle
{
    private static readonly string Example = @"[9] [*9] [/2] [1->9] [oct] [bksp]";
    private static readonly IEnumerable<MicrowaveButton> TestData = Helpers.MicrowaveButtons.Parse( Example );
    private static readonly IEnumerable<MicrowaveButton> Data = Helpers.MicrowaveButtons.Parse( AoCInput.GetPuzzleData( 2026, 5 ) );
    public void Part1()
    {
        var data = Data.ToList();
        var display = new MicrowaveDisplay();
        var result = Graph.BFS( display, curr => data.Select( b => curr.Apply( b ) ) )
        .TakeWhile( item => item.dist <= 3 )
        .GroupBy( item => item.node.ToLong() )
        .Sum( g => g.Key );
        Console.WriteLine( result );
    }

    public void Part2()
    {
        var data = Data.ToList();
        var display = new MicrowaveDisplay();
        var result = Graph.BFS( display, curr => data
            .Select( b => curr.Apply( b ) )
            .Where( cand => cand.ToLong() < 10_000 )
        )
        .GroupBy( item => item.node.ToLong() )
        .Sum( g => g.Key );
        Console.WriteLine( result );
    }
}

public record struct MicrowaveButton( int d1, int d2, string action );

public struct MicrowaveDisplay : IEquatable<MicrowaveDisplay>
{
    public MicrowaveDisplay() { }
    public List<int> Digits { get; private set; } = new() { 0 };


    public override string ToString()
    {
        return string.Concat( Digits );
    }

    public long ToLong()
    {
        return Convert.ToInt64( ToString() );
    }

    public bool IsEmpty()
    {
        return Digits.Count() == 1 && Digits.First() == 0;
    }

    public MicrowaveDisplay Apply( MicrowaveButton button )
    {
        switch ( button.action )
        {
            case "none":
                return applyDigit( button.d1 );
            case "*":
                return applyMult( button.d1 );
            case "/":
                return applyDiv( button.d1 );
            case "replace":
                return applyReplace( button.d1, button.d2 );
            case "oct":
                return applyOct();
            case "backspace":
                return applyBackspace();
            default:
                throw new Exception( $"Unexpected action '{button.action}'" );
        }
    }

    private MicrowaveDisplay applyDigit( int digit )
    {
        if ( IsEmpty() ) return new MicrowaveDisplay { Digits = [digit] };

        return new MicrowaveDisplay {
            Digits = [.. Digits, digit]
        };
    }

    private MicrowaveDisplay applyMult( int d )
    {
        var asNumber = ToLong();
        asNumber *= d;
        return new MicrowaveDisplay {
            Digits = [.. asNumber.ToString().Select( d => d - '0' )]
        };
    }

    private MicrowaveDisplay applyDiv( int d )
    {
        var asNumber = Convert.ToInt64( String.Concat( Digits ) );
        asNumber /= d;
        return new MicrowaveDisplay {
            Digits = [.. asNumber.ToString().Select( d => d - '0' )]
        };
    }

    private MicrowaveDisplay applyReplace( int from, int to )
    {
        return new MicrowaveDisplay {
            Digits = Digits.ConvertAll( d => d == from ? to : d ).ToList()
        };
    }

    private MicrowaveDisplay applyOct()
    {
        var asDec = ToLong();
        var asOct = Convert.ToString( asDec, 8 );
        return new MicrowaveDisplay {
            Digits = [.. asOct.ToString().Select( d => d - '0' )]
        };
    }

    private MicrowaveDisplay applyBackspace()
    {
        if ( Digits.Count() <= 1 ) return new MicrowaveDisplay();

        return new MicrowaveDisplay {
            Digits = [.. Digits.Take( Digits.Count() - 1 )]
        };
    }

    public bool Equals( MicrowaveDisplay other ) => ToLong() == other.ToLong();

    public override int GetHashCode() => ToLong().GetHashCode();
}
static partial class Helpers
{
    public static readonly Parser<int> Digit =
        Parse.Digit.Once().Select( d => d.First() - '0' );

    public static readonly Parser<MicrowaveButton> DigitButton =
        Digit.Select( d => new Y2026.MicrowaveButton( d, 0, "none" ) );

    public static readonly Parser<MicrowaveButton> OpButton =
        Parse.Chars( ['*', '/'] ).Then( op => Digit.Select( d => new MicrowaveButton( d, 0, op.ToString() ) ) );

    public static readonly Parser<MicrowaveButton> OctButton =
        Parse.String( "oct" ).Select( _ => new MicrowaveButton( 0, 0, "oct" ) );

    public static readonly Parser<MicrowaveButton> ReplaceButton =
        Digit.Then( d1 => Parse.String( "->" ).Select( _ => d1 ) ).Then(
            d1 => Digit.Select( d2 => new MicrowaveButton( d1, d2, "replace" ) )
        );

    public static readonly Parser<MicrowaveButton> BackspaceButton =
        Parse.String( "bksp" ).Select( _ => new MicrowaveButton( 0, 0, "backspace" ) );
    public static readonly Parser<MicrowaveButton> MicrowaveButton =
        Parse.Char( '[' ).Then( _ =>
            ReplaceButton
            .Or( OpButton )
            .Or( DigitButton )
            .Or( OctButton )
            .Or( BackspaceButton )
        ).Then( b => Parse.Char( ']' ).Select( _ => b ) );

    public static readonly Parser<IEnumerable<MicrowaveButton>> MicrowaveButtons =
        MicrowaveButton.DelimitedBy( Parse.WhiteSpace );

}
