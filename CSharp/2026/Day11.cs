using System.Text;
using AoC.Utils;
using Sprache;

namespace AoC.Y2026;

public sealed class Day11 : IPuzzle
{
    private static readonly string Example = @"acc = acc + 48 if acc < 460
acc = 1538 - acc
acc = 2109 - acc if acc > 1055
acc = acc + 513
acc = acc + -8 if acc > 1554
acc = 3937 - acc
acc = 4773 - acc if acc > 2385
acc = acc + 1 if acc > 2380
acc = 4765 - acc if acc < 2382
acc = acc + -1 if acc < 2384
acc = 4769 - acc if acc < 2385
acc = acc + -359";

    private static IEnumerable<Instruction> TestData = Helpers.AllInstructions.Parse( Example ).ToList();
    private static IEnumerable<Instruction> Data = Helpers.AllInstructions.Parse( AoCInput.GetPuzzleData( 2026, 11 ) ).ToList();

    public void Part1()
    {
        var data = Data;
        var result = data.Aggregate( 2026L, ( acc, instr ) => instr.Evaluate( acc ) );
        Console.WriteLine( result );
    }

    public void Part2()
    {
        var data = Data;
        var want = new Interval<long>( 2026, 2026 );
        IEnumerable<Interval<long>> seed = new List<Interval<long>> { want };
        var result = data.Reverse().Aggregate( seed, ( acc, inst ) => {
            return acc.Select( interval => inst.Inverse( interval ) ).Flatten().ToList();
        } ).Sum( seg => seg.Count() );
        Console.WriteLine( result );
    }
}

public record struct LinearSegment( long x, long y, bool leftOf, bool positive )
{
    private Interval<long> Range()
    {
        if ( leftOf && positive ) return new Interval<long>( long.MinValue, y );
        if ( leftOf && !positive ) return new Interval<long>( y, long.MaxValue );
        if ( !leftOf && positive ) return new Interval<long>( y, long.MaxValue );
        return new Interval<long>( long.MinValue, y );
    }

    private Interval<long> Domain()
    {
        if ( leftOf ) return new Interval<long>( long.MinValue, x );
        return new Interval<long>( x, long.MaxValue );
    }

    public Interval<long>? FromRangeToDomain( Interval<long> ys )
    {
        var intersection = Range().Intersect( ys );
        if ( intersection == null ) return null;
        var normalized = intersection! - y;
        if ( leftOf == positive ) normalized = -1 * normalized;
        // Now we need to map these to xs... somehow.
        if ( leftOf ) return x - normalized;
        return x + normalized;
    }
}

public record struct Instruction( char op, IAccumulateLeaf lhs, IAccumulateLeaf rhs, AccumulateCondition? cond )
{
    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append( $"acc = {lhs} {op} {rhs}" );
        if ( cond != null ) sb.Append( $" if {cond}" );
        return sb.ToString();
    }

    public (LinearSegment left, LinearSegment right) ToSegments()
    {
        if ( cond == null ) throw new Exception( "We shouldn't be here!" );
        // When is the linear segment of the left positive?
        var leftPositive = cond.Value.op == '>' || lhs.IsAcc();
        var leftX = cond.Value.num;
        long leftY;
        if ( cond.Value.op == '<' )
        {
            leftY = lhs.IsAcc() ? (( Long ) rhs).num : (( Long ) lhs).num;
            leftX -= 1;
            if ( lhs.IsAcc() ) leftY += leftX;
            else leftY -= leftX;
        }
        else
        {
            leftY = leftX;
        }
        // Finally done with left segment!
        var left = new LinearSegment( leftX, leftY, true, leftPositive );
        // When is the linear segment on the right positive?
        var rightPositive = cond.Value.op == '<' || lhs.IsAcc();
        var rightX = leftX + 1;
        long rightY;
        if ( cond.Value.op == '>' )
        {
            rightY = lhs.IsAcc() ? (( Long ) rhs).num : (( Long ) lhs).num;
            if ( lhs.IsAcc() ) rightY += rightX;
            else rightY -= rightX;
        }
        else
        {
            rightY = rightX;
        }
        var right = new LinearSegment( rightX, rightY, false, rightPositive );
        return (left, right);
    }

    public long Evaluate( long acc )
    {
        if ( cond is AccumulateCondition condition && !condition.Evaluate( acc ) )
        {
            return acc;
        }

        var lhsValue = lhs.Evaluate( acc );
        var rhsValue = rhs.Evaluate( acc );

        return op switch {
            '+' => lhsValue + rhsValue,
            '-' => lhsValue - rhsValue,
            _ => throw new Exception( $"Invalid op '{op}'" )
        };
    }

    public IEnumerable<Interval<long>> Inverse( Interval<long> interval )
    {
        if ( cond == null )
        {
            yield return InverseWithoutCondition( interval );
            yield break;
        }
        var (left, right) = ToSegments();
        var leftI = left.FromRangeToDomain( interval );
        var rightI = right.FromRangeToDomain( interval );

        if ( leftI != null && rightI != null && leftI.Value.Dist( rightI.Value ) <= 1 )
        {
            yield return leftI.Value.Union( rightI.Value );
            yield break;
        }
        if ( leftI != null ) yield return leftI.Value;
        if ( rightI != null ) yield return rightI.Value;
    }

    private Interval<long> InverseWithoutCondition( Interval<long> interval )
    {
        var accIsLeft = lhs.IsAcc();
        var num = accIsLeft ? (( Long ) rhs).num : (( Long ) lhs).num;
        // If "acc" is LHS, it's always as an expression of the type  "y = acc + num"
        if ( accIsLeft ) return interval - num;
        // If acc is RHS, it's always as an expression of the type y = num - acc => acc = num - y
        return num - interval;
    }

}

public interface IAccumulateLeaf
{
    bool IsAcc();

    string ToString();

    long Evaluate( long acc );
}
public record struct Acc() : IAccumulateLeaf
{
    public bool IsAcc() => true;
    public override string ToString()
    {
        return "acc";
    }

    public long Evaluate( long acc ) => acc;
}
public record struct Long( long num ) : IAccumulateLeaf
{
    public bool IsAcc() => false;
    public override string ToString()
    {
        return num.ToString();
    }

    public long Evaluate( long acc ) => num;
}

public record struct AccumulateCondition( char op, long num )
{
    public override string ToString()
    {
        return $"acc {op} {num}";
    }

    public bool Evaluate( long acc )
    {
        switch ( op )
        {
            case '<':
                return acc < num;
            case '>':
                return acc > num;
            default:
                throw new Exception( $"Invalid op '{op}'" );
        }
    }
};

internal partial class Helpers
{
    public static Parser<Acc> AccLeaf = Parse.String( "acc" ).Select( _ => new Acc() );
    public static Parser<long> SignedLong = Parse.Char( '-' ).Optional().Then( c => Long.Select( l => {
        if ( c.IsDefined ) return -l;
        return l;
    } ) );
    public static Parser<Long> LongLeaf = SignedLong.Select( l => new Long( l ) );

    public static Parser<IAccumulateLeaf> Leaf = AccLeaf.Select( acc => acc as IAccumulateLeaf )
    .Or( LongLeaf.Select( l => l as IAccumulateLeaf ) );

    public static Parser<AccumulateCondition> AccCondition = Parse.String( " if acc " )
    .Then( _ => Parse.Chars( ['<', '>'] ) )
    .Then( op => Parse.WhiteSpace.Select( _ => op ) )
    .Then( op => SignedLong.Select( l => (op, l) ) )
    .Select( item => new AccumulateCondition( item.op, item.l ) );

    public static Parser<Instruction> AccumulutateInstruction =
        Parse.String( "acc = " ).Then( _ => Leaf )
        .Then( lhs => Parse.WhiteSpace.Then( _ => Parse.Chars( ['+', '-'] )
            .Then( op => Parse.WhiteSpace.Select( _ => op ) )
            .Select( op => (lhs, op) ) ) )
        .Then( item => Leaf.Select( rhs => (item.op, item.lhs, rhs) ) )
        .Then( item => AccCondition.Optional().Select( cond => {
            if ( cond.IsDefined ) return new Instruction( item.op, item.lhs, item.rhs, cond.Get() );
            return new Instruction( item.op, item.lhs, item.rhs, null );
        } ) );

    public static Parser<IEnumerable<Instruction>> AllInstructions = AccumulutateInstruction.DelimitedBy( Parse.LineEnd );
}
