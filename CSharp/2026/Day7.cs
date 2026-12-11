using System.Text;
using AoC.Utils;
using MathNet.Numerics.LinearAlgebra;
using Sprache;
namespace AoC.Y2026;

public sealed class Day7 : IPuzzle
{
    private static readonly string Example = @"A is at 10606,13707
B is +17,-161 from A
C is -91,+60 from D
E is at 10379,13888
G is +0,-0 from H
SHOVEL is between F and C
F is at 9960,13817
D is between E and B";

    private static readonly LocationInstructions TestData = LocationInstructions.FromString( Example );
    private static readonly LocationInstructions Data = LocationInstructions.FromString( AoCInput.GetPuzzleData( 2026, 7 ) );

    public void Part1()
    {
        var data = Data;
        Console.WriteLine( data.LocationFor( "SHOVEL" ) );
    }

    public void Part2()
    {
        var data = Data;
        var ident = "X";
        var positions = LocationMatrix.FromInstructions( data.Instructions );
        Console.WriteLine( positions.PositionAt( ident ) );
    }
}

public record struct LocationRelation( string tpe, Node2D<long> coord, Tangent2D<long> from, string Ident1, string Ident2 )
{
    public override string ToString()
    {
        switch ( tpe )
        {
            case "at":
                return $"at {coord}";
            case "from":
                return $"{from} from {Ident1}";
            case "between":
                return $"between {Ident1} and {Ident2}";
            default:
                throw new Exception( $"Unexpected relation type '{tpe}'" );
        }
    }

    public bool Has( string ident ) => ident == Ident1 || ident == Ident2;
}

public class LocationMatrix
{
    public List<string> Idents = new();
    public Matrix<double> Positions = Matrix<double>.Build.DenseIdentity( 0 );
    public static LocationMatrix FromInstructions( List<LocationInstruction> instructions )
    {
        var allIdents = instructions.Select( inst => new List<string>() { inst.Ident, inst.Relation.Ident1, inst.Relation.Ident2 } )
            .Flatten()
            .Where( ident => ident != "" )
            .ToHashSet()
            .ToList();

        var indexOf = ( string ident ) => {
            return allIdents.IndexOf( ident );
        };

        var N = allIdents.Count();
        var rows = new List<Vector<double>>();
        var rhsRows = new List<Vector<double>>();

        foreach ( var inst in instructions )
        {
            var row = Vector<double>.Build.Dense( N, 0.0 );
            var rhsRow = Vector<double>.Build.Dense( 2, 0.0 );
            switch ( inst.Relation.tpe )
            {
                case "at":
                    row[indexOf( inst.Ident )] = 1.0;
                    var X = inst.Relation.coord;
                    rhsRow[0] = X.X;
                    rhsRow[1] = X.Y;
                    break;
                case "from":
                    row[indexOf( inst.Ident )] = 1.0;
                    row[indexOf( inst.Relation.Ident1 )] = -1.0;
                    var T = inst.Relation.from;
                    rhsRow[0] = T.X;
                    rhsRow[1] = T.Y;
                    break;
                case "between":
                    row[indexOf( inst.Ident )] = 2.0;
                    row[indexOf( inst.Relation.Ident1 )] = -1.0;
                    row[indexOf( inst.Relation.Ident2 )] = -1.0;
                    break;
                default:
                    throw new Exception( $"Unexpected operation '{inst.Relation.tpe}'" );
            }
            rows.Add( row );
            rhsRows.Add( rhsRow );
        }
        var A = Matrix<double>.Build.DenseOfRowVectors( rows.ToArray() );
        var b = Matrix<double>.Build.DenseOfRowVectors( rhsRows.ToArray() );
        var SVD = A.Svd( true );
        var s = SVD.S;
        int r = RankFromTolerance( s, A.RowCount, A.ColumnCount );

        var Ur = SVD.U.SubMatrix( 0, A.RowCount, 0, r );
        var VTr = SVD.VT.SubMatrix( 0, r, 0, A.ColumnCount );

        var c0 = Ur.TransposeThisAndMultiply( b.Column( 0 ) ).PointwiseDivide( s.SubVector( 0, r ) );
        var c1 = Ur.TransposeThisAndMultiply( b.Column( 1 ) ).PointwiseDivide( s.SubVector( 0, r ) );

        var x = VTr.TransposeThisAndMultiply( Matrix<double>.Build.DenseOfColumns( [c0, c1] ) );

        return new LocationMatrix {
            Idents = allIdents,
            Positions = x
        };
    }

    static int RankFromTolerance( Vector<double> s, int m, int n )
    {
        const double eps = 2.220446049250313e-16;
        double tol = s[0] * System.Math.Max( m, n ) * eps;
        int r = 0;
        while ( r < s.Count && s[r] > tol ) r++;
        return r;
    }

    public (double, double) PositionAt( string ident )
    {
        var index = Idents.IndexOf( ident );
        return (Positions[index, 0], Positions[index, 1]);
    }
}
public record struct LocationInstruction( string Ident, LocationRelation Relation )
{
    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append( $"{Ident} is " );
        sb.Append( $"{Relation}" );
        return sb.ToString();
    }

    public bool Has( string ident ) =>
        Ident == ident || Relation.Ident1 == ident || Relation.Ident2 == ident;

    public IEnumerable<string> NeighborsFrom( string ident )
    {
        switch ( Relation.tpe )
        {
            case "from":
                if ( Ident == ident ) yield return Relation.Ident1;
                if ( Relation.Ident1 == ident ) yield return Ident;
                break;
            case "between":
                if ( Ident == ident )
                {
                    yield return Relation.Ident1;
                    yield return Relation.Ident2;
                }
                else
                {
                    yield return Ident;
                }
                break;
        }
    }

    public int CompareBetweens( LocationInstruction rinst )
    {
        if ( rinst.Relation.tpe != "between" ) return -1;
        int count = 0;
        if ( Ident == rinst.Ident ) count += 1;
        if ( Relation.Ident1 == rinst.Relation.Ident1 ) count += 1;
        if ( Relation.Ident2 == rinst.Relation.Ident2 ) count += 1;
        if ( Relation.Ident1 == rinst.Relation.Ident2 ) count += 1;
        if ( Relation.Ident2 == rinst.Relation.Ident1 ) count += 1;
        return count;
    }

    public (string lhs, string rhs) XOR( LocationInstruction rinst )
    {
        if ( Ident != rinst.Ident ) return (Ident, rinst.Ident);
        if ( Relation.Ident1 == rinst.Relation.Ident1 ) return (Relation.Ident2, Relation.Ident2);
        if ( Relation.Ident2 == rinst.Relation.Ident2 ) return (Relation.Ident1, rinst.Relation.Ident1);
        if ( Relation.Ident1 == rinst.Relation.Ident2 ) return (Relation.Ident2, rinst.Relation.Ident1);
        return (Relation.Ident1, rinst.Relation.Ident2);
    }
}

public record struct DFSState( string ident, LocationInstruction inst )
{
    public IEnumerable<DFSState> Next( IEnumerable<LocationInstruction> instructions )
    {
        var id1 = ident;
        return inst.NeighborsFrom( ident )
        .Select( id2 => instructions
            .Where( in2 => in2.Ident == id2 )
            .Select( in2 => new DFSState( id2, in2 ) )
        ).Flatten();
    }

    public Node2D<long> Resolve( Dictionary<string, Node2D<long>> locations )
    {
        if ( locations.Keys.Contains( ident ) ) return locations[ident];

        Node2D<long> pos;
        switch ( inst.Relation.tpe )
        {
            case "at":
                pos = inst.Relation.coord;
                break;
            case "from":
                pos = locations[inst.Relation.Ident1] + inst.Relation.from;
                break;
            case "between":
                var x1 = locations[inst.Relation.Ident1];
                var x2 = locations[inst.Relation.Ident2];
                pos = new Node2D<long>( (x1.X + x2.X) / 2, (x1.Y + x2.Y) / 2 );
                break;
            default:
                throw new Exception( $"Invalid relation type '{inst.Relation.tpe}'" );
        }
        locations[ident] = pos;
        return pos;
    }
};

public class DFSLocationVisited : IGraphVisitedSet<DFSState>
{
    private HashSet<string> Explored { get; set; } = new();

    public bool Contains( DFSState state ) => Explored.Contains( state.ident );
    public bool Contains( string ident ) => Explored.Contains( ident );
    public bool Add( DFSState state ) => Explored.Add( state.ident );
}

public struct LocationInstructions()
{
    public List<LocationInstruction> Instructions { get; set; } = new();
    public Dictionary<string, Node2D<long>> Locations { get; private set; } = new();

    private void SetLocation( string ident, Node2D<long> pos )
    {
        //Console.WriteLine($"Set {ident} to {pos}");
        Locations[ident] = pos;
    }

    public IEnumerable<LocationInstruction> InstructionsWith( string ident ) =>
        Instructions.Where( item => item.Ident == ident || item.Relation.Has( ident ) );

    public IEnumerable<string> AllIdentifiers()
    {
        var set = new HashSet<string>();
        foreach ( var inst in Instructions )
        {
            set.Add( inst.Ident );
            if ( inst.Relation.Ident1 != "" ) set.Add( inst.Relation.Ident1 );
            if ( inst.Relation.Ident2 != "" ) set.Add( inst.Relation.Ident2 );
        }
        return set;
    }
    public bool Sweep()
    {
        bool changed = false;
        foreach ( var instruction in Instructions )
        {
            var ident = instruction.Ident;
            var rel = instruction.Relation;
            switch ( rel.tpe )
            {
                case "at":
                    if ( !HasLocation( ident ) )
                    {
                        changed = true;
                        SetLocation( ident, rel.coord );
                    }
                    break;
                case "from":
                    if ( HasLocations( ident, rel.Ident1 ) == 1 )
                    {
                        if ( !HasLocation( ident ) )
                        {
                            changed = true;
                            SetLocation( ident, Locations[rel.Ident1] + rel.from );
                        }
                        if ( !HasLocation( rel.Ident1 ) )
                        {
                            changed = true;
                            SetLocation( rel.Ident1, Locations[ident] + (-rel.from) );
                        }
                    }
                    break;
                case "between":
                    if ( HasLocations( ident, rel.Ident1, rel.Ident2 ) == 2 )
                    {
                        if ( !HasLocation( ident ) )
                        {
                            changed = true;
                            var x1 = Locations[rel.Ident1];
                            var x2 = Locations[rel.Ident2];
                            SetLocation( ident, new Node2D<long>( (x1.X + x2.X) / 2, (x1.Y + x2.Y) / 2 ) );
                        }
                        if ( !HasLocation( rel.Ident1 ) )
                        {
                            changed = true;
                            var x1 = Locations[ident];
                            var x2 = Locations[rel.Ident2];
                            SetLocation( rel.Ident1, new Node2D<long>( 2 * x1.X - x2.X, 2 * x1.Y - x2.Y ) );
                        }
                        if ( !HasLocation( rel.Ident2 ) )
                        {
                            changed = true;
                            var x1 = Locations[ident];
                            var x2 = Locations[rel.Ident1];
                            SetLocation( rel.Ident2, new Node2D<long>( 2 * x1.X - x2.X, 2 * x1.Y - x2.Y ) );
                        }
                    }
                    if ( HasLocations( ident, rel.Ident1, rel.Ident2 ) == 1 )
                    {
                        // In this case we need to check if there's a similar line we can use
                        // to reduce a free variable
                        foreach ( var (lhs, rhs) in CloseBetweens( instruction ) )
                        {
                            if ( Locations.ContainsKey( lhs ) && !Locations.ContainsKey( rhs ) )
                            {
                                changed = true;
                                SetLocation( rhs, Locations[lhs] );
                            }
                            if ( Locations.ContainsKey( rhs ) && !Locations.ContainsKey( lhs ) )
                            {
                                changed = true;
                                SetLocation( lhs, Locations[rhs] );
                            }
                        }
                    }
                    if ( HasLocations( ident, rel.Ident1, rel.Ident2 ) == 0 )
                    {
                        // We should now attempt to find diamond shapes:
                        var A = rel.Ident1;
                        // Pairs (D, T) so that A = D+T;
                        var ADs = From( A ).ToList();
                        var B = rel.Ident2;
                        // Pairs (E, T) so that B = E+T;
                        var BEs = From( B ).ToList();
                        // Now find any instruction with B and E at its legs, and the center is known.
                        var instructions = Instructions;
                        var locs = Locations;
                        var calc = ADs.CrossProduct( BEs ).Select( p =>
                            (p, instructions
                                .Where( rinst => rinst.Relation.tpe == "between" && locs.ContainsKey( rinst.Ident ) &&
                                ((rinst.Relation.Ident1 == p.Item1.Item1 && rinst.Relation.Ident2 == p.Item2.Item1) ||
                                (rinst.Relation.Ident1 == p.Item2.Item1 && rinst.Relation.Ident2 == p.Item1.Item1))
                                ).Select( rinst => rinst.Ident ))
                        );
                        foreach ( var (((D, k, sc1, si1), (E, l, sc2, si2)), Fs) in calc )
                        {
                            if ( sc1 != sc2 || si1 != si2 ) continue;
                            foreach ( var F in Fs )
                            {
                                changed = true;
                                SetLocation( ident, Locations[F] + (k + l) / 2 );
                            }
                        }
                    }
                    break;
            }
        }
        return changed;
    }

    public IEnumerable<(string target, Tangent2D<long> vec, int pow, int sign)> From( string ident )
    {
        // The tuple (B, T, sc, si) should at all points encode that
        // B = si*2^pow^sc*A + T
        var source = (ident, new Tangent2D<long>( 0, 0 ), 0, 1);

        var instructions = Instructions;
        var data = this;
        Console.WriteLine( $"Sweeping {ident}" );
        return Graph.BFS(
            source,
            node => instructions.Where( inst => inst.Relation.tpe == "from" &&
                (inst.Relation.Ident1 == node.ident || inst.Ident == node.ident)
                ).Select( inst => {
                    if ( node.ident == inst.Ident )
                    {
                        return (inst.Relation.Ident1, node.Item2 + inst.Relation.from, node.Item3, node.Item4);
                    }
                    return (inst.Ident, node.Item2 - inst.Relation.from, node.Item3, node.Item4);
                } )
                .Then( data.EqualBetweensFor( node.ident )
                    .Select( rident => (rident, node.Item2, node.Item3, node.Item4) )
                )
                .Then( data.ConnectThroughBetween( node.ident, node.Item2 )
                    .Select( item => (item.ident, node.Item2 + item.vec, node.Item3 + item.scale, node.Item4 * item.sign) )
                )
        ).Select( item => {
            Console.WriteLine( $"At {item.node}" );
            return item.node;
        } );
    }

    private IEnumerable<string> EqualBetweensFor( string ident )
    {
        // We want to find any pair of "between" relations that state that ident equal
        // to some other node.
        var instruction = Instructions;
        var data = this;
        return Instructions.Where( inst => inst.Relation.tpe == "between" && inst.Has( ident ) )
            .Select( inst => data.CloseBetweens( inst )
                .Where( p => p.lhs == ident )
                .Select( p => p.rhs )
            ).Flatten();
    }

    private IEnumerable<(string ident, Tangent2D<long> vec, int scale, int sign)> ConnectThroughBetween( string ident, Tangent2D<long> vec )
    {
        var self = this;
        return Instructions.Where( inst => inst.Relation.tpe == "between" &&
            inst.Relation.Has( ident ) && self.NumFoundIn( inst ) == 1 &&
            !self.HasLocation( ident )
        ).Select( inst => {
            // At this point A = si*2^sc*A' + T
            var A = ident;
            Tangent2D<long> C = new( 0, 0 );
            string B = "";
            // The B - A' - C case: 2A = B + C
            // Assume C is already found, then:
            // => B = 2A - C
            if ( A == inst.Ident )
            {
                if ( self.HasLocation( inst.Relation.Ident1 ) )
                {
                    C = self.Locations[inst.Relation.Ident1].ToTangent();
                    B = inst.Relation.Ident2;
                }
                else
                {
                    C = self.Locations[inst.Relation.Ident2].ToTangent();
                    B = inst.Relation.Ident1;
                }
                return (B, 2 * vec - C, 1, 1);
            }
            // A - C - B: 2C = A + B => B = 2C - A
            // A - B - C: 2B = A + C => B = (A + C)/2
            if ( self.HasLocation( inst.Ident ) )
            {
                C = self.Locations[inst.Ident].ToTangent();
                B = ident == inst.Relation.Ident1 ? inst.Relation.Ident2 : inst.Relation.Ident1;
                return (B, 2 * C - vec, 0, -1);
            }
            else
            {
                B = inst.Ident;
                var Cid = ident == inst.Relation.Ident1 ? inst.Relation.Ident2 : inst.Relation.Ident1;
                C = self.Locations[Cid].ToTangent();
                return (B, (vec + C) / 2, -1, 1);
            }
        } );
    }

    private int NumFoundIn( LocationInstruction inst ) =>
        HasLocations( inst.Ident, inst.Relation.Ident1, inst.Relation.Ident2 );

    public IEnumerable<(string lhs, string rhs)> CloseBetweens( LocationInstruction inst )
    {
        if ( inst.Relation.tpe != "between" )
        {
            throw new Exception( $"What are you even doing here with {inst}" );
        }
        // Go through every instruction:
        return Instructions.Where( rinst => inst.CompareBetweens( rinst ) == 2 )
        .Select( rinst => {
            //Console.WriteLine($"'{inst}' and '{rinst}' are close!");
            return inst.XOR( rinst );
        } );
    }

    public bool HasLocation( string ident ) => Locations.Keys.Contains( ident );
    public int HasLocations( params string[] idents )
    {
        int count = 0;
        foreach ( var ident in idents )
        {
            if ( HasLocation( ident ) ) count += 1;
        }
        return count;
    }
    public Node2D<long> LocationFor( string ident )
    {
        var explored = new DFSLocationVisited();
        var source = new DFSState( ident, InstructionsWith( ident ).First() );

        var instructions = Instructions;
        var locs = new Dictionary<string, Node2D<long>>();
        var dfs = Graph.DFS(
            source,
            node => {
                var nexts = node.Next( instructions );
                return nexts;
            },
            explored
        );
        foreach ( var node in dfs )
        {
            node.Resolve( locs );
            if ( node.ident == ident ) return locs[ident];
        }
        throw new Exception( $"Unable to resolve '{ident}'" );
    }

    public static LocationInstructions FromString( string s )
    {
        return new LocationInstructions {
            Instructions = [.. Helpers.LocationInstructions.Parse( s )]
        };
    }

    public override string ToString()
    {
        return string.Join( '\n', Instructions );
    }
}
static partial class Helpers
{
    public static readonly Parser<string> LocationName =
        Parse.Letter.AtLeastOnce().Select( chrs => string.Concat( chrs ) );

    public static readonly Parser<LocationRelation> AtCoordinate =
        Parse.String( "at " )
        .Then( _ => Long.Select( x => x ) )
        .Then( x => Parse.Char( ',' ).Select( _ => x ) )
        .Then( x => Long.Select( y => {
            var result = new LocationRelation( "at", new Node2D<long>( x, y ), new Tangent2D<long>( 0, 0 ), "", "" );
            return result;
        } ) );

    public static readonly Parser<LocationRelation> FromOtherCoordinate =
        Parse.Chars( ['+', '-'] )
        .Then( s => Long.Select( x => s == '-' ? -x : x ) )
        .Then( x => Parse.Char( ',' ).Select( _ => x ) )
        .Then( x => Parse.Chars( ['+', '-'] )
            .Then( s => Long.Select( y => s == '-' ? -y : y ) )
            .Select( y => new Tangent2D<long>( x, y ) )
        ).Then( t => Parse.String( " from " ).Select( _ => t ) )
        .Then( t => LocationName.Select( ident => {
            var result = new LocationRelation( "from", new Node2D<long>(), t, ident, "" );
            return result;
        } ) );

    public static readonly Parser<LocationRelation> BetweenOtherCoordinates =
        Parse.String( "between " )
        .Then( _ => LocationName.Select( i1 => i1 ) )
        .Then( i1 => Parse.String( " and " ).Select( _ => i1 ) )
        .Then( i1 => LocationName.Select( i2 =>
            new LocationRelation( "between", new Node2D<long>( 0, 0 ), new Tangent2D<long>( 0, 0 ), i1, i2 )
        ) );

    public static readonly Parser<LocationInstruction> LocationInstruction =
        LocationName.Then( ident => Parse.String( " is " ).Select( _ => ident ) )
        .Then( ident => AtCoordinate
            .Or( FromOtherCoordinate )
            .Or( BetweenOtherCoordinates )
            .Select( rel => (ident, rel) ) )
        .Select( item => new LocationInstruction( item.ident, item.rel ) );

    public static readonly Parser<IEnumerable<LocationInstruction>> LocationInstructions =
        LocationInstruction.DelimitedBy( Parse.LineEnd );
}
